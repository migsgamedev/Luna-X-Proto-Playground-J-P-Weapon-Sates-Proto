using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Configuration")]
    [SerializeField] public WeaponData data;
    [SerializeField] private int currentAmmo;

    [Header("Visuals")]
    [SerializeField] private SpriteRenderer weaponSpriteRenderer;
    [SerializeField] private Transform muzzlePoint;
    private LineRenderer laserLine; // For drawing laser beam

    // State
    private bool isEquipped = false;
    private float lastShotTime = 0f;
    private bool isFiring = false;

    // Properties
    public WeaponData Data => data;
    public int CurrentAmmo => currentAmmo;
    public bool IsEquipped => isEquipped;
    public Transform MuzzlePoint => muzzlePoint;

    public bool IsFiring => isFiring;

    // Core methods
    public bool CanShoot()
    {
        return isEquipped &&
               currentAmmo > 0 &&
               Time.time >= lastShotTime + (1f / data.fireRate);
    }

    public void Shoot()
    {
        if (!CanShoot()) return;

        // Play shoot animation/sound
        PlayShootEffects();

        // Execute shooting based on weapon behavior
        ExecuteShooting();

        // Update state
        currentAmmo--;
        lastShotTime = Time.time;

        // Notify if empty
        if (currentAmmo <= 0)
        {
            OnWeaponEmpty();
        }
    }

    private void ExecuteShooting()
    {
        switch (data.weaponBehavior)
        {
            case WeaponBehavior.Projectile:
                ShootProjectile();
                break;

            case WeaponBehavior.Stream:
                ShootRaycast();
                break;

            case WeaponBehavior.Melee:
                PerformMelee();
                break;
        }
    }

    private void 
        ShootProjectile()
    {
        if (data.projectilePrefab == null)
        {
            Debug.LogError($"No projectile prefab assigned to {data.weaponName}!");
            return;
        }

        Vector3 spawnPosition = muzzlePoint?.position ?? transform.position;
        Vector2 direction = transform.right * Mathf.Sign(transform.lossyScale.x);

        var projectile = Instantiate(data.projectilePrefab, spawnPosition, Quaternion.identity);

        // Configure projectile
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * data.projectileSpeed;
        }

        // Set damage
        Projectile proj = projectile.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.SetDamage(data.damage);
        }
    }

    private void ShootRaycast()
    {
        Vector2 origin = muzzlePoint?.position ?? transform.position;
        Vector2 direction = transform.right * Mathf.Sign(transform.lossyScale.x);

        RaycastHit2D hit = Physics2D.Raycast(origin, direction, data.raycastRange, data.hitLayers);

        // Draw laser beam
        if (laserLine != null)
        {
            laserLine.enabled = true;
            laserLine.SetPosition(0, origin);
            laserLine.SetPosition(1, hit.collider != null ? hit.point : origin + direction * data.raycastRange);

            // Hide after short time
            CancelInvoke(nameof(HideLaser));
            Invoke(nameof(HideLaser), 0.1f);
        }

        if (hit.collider != null)
        {
            // Check for IDamageable component
            IDamageable damageable = hit.collider.GetComponent<IDamageable>();
            damageable?.TakeDamage(data.damage);

            // Alternative: Check in parent or GetComponentInParent for nested objects
            if (damageable == null)
                damageable = hit.collider.GetComponentInParent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(data.damage);

                // Optional: Spawn hit effect
                if (data.hitEffectPrefab != null)
                {
                    Instantiate(data.hitEffectPrefab, hit.point, Quaternion.identity);
                }
            }
            else
            {
                // Hit something that's not damageable (wall, etc.)
                Debug.Log($"Hit {hit.collider.name} but it's not damageable");
            }
        }
    }

    private void HideLaser()
    {
        if (laserLine != null) laserLine.enabled = false;
    }

    private void InitializeLaser()
    {
        // Create LineRenderer component for laser beam
        laserLine = gameObject.AddComponent<LineRenderer>();
        laserLine.startWidth = 0.1f;
        laserLine.endWidth = 0.05f;
        laserLine.material = new Material(Shader.Find("Sprites/Default"));
        laserLine.startColor = Color.red;
        laserLine.endColor = Color.yellow;
        laserLine.enabled = false;
    }

    private void PerformMelee()
    {
        // Melee weapon implementation
        Collider2D[] hits = Physics2D.OverlapCircleAll(muzzlePoint.position, data.meleeRange, data.hitLayers);

        foreach (var hit in hits)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            damageable?.TakeDamage(data.damage);
        }
    }

    private void PlayShootEffects()
    {
        // Play sound
        if (data.shootSound != null)
        {
            AudioSource.PlayClipAtPoint(data.shootSound, transform.position);
        }

        // Muzzle flash
        if (data.muzzleFlashPrefab != null && muzzlePoint != null)
        {
            Instantiate(data.muzzleFlashPrefab, muzzlePoint.position, muzzlePoint.rotation);
        }
    }

    private void OnWeaponEmpty()
    {
        Debug.Log($"{data.weaponName} is empty!");
        // Could trigger reload, weapon switch, etc.
    }

    // For stream weapons (lasers, flamethrowers)
    public void StartFiring() => isFiring = true;
    public void StopFiring() => isFiring = false;

    public void UpdateFiring()
    {
        if (isFiring && data.IsStreamWeapon && CanShoot())
        {
            Shoot();
        }
    }

    // Equip/Unequip
    public void OnEquip()
    {
        isEquipped = true;
        if (weaponSpriteRenderer != null)
            weaponSpriteRenderer.enabled = false; // Hide pickup sprite
    }

    public void OnUnequip()
    {
        isEquipped = false;
    }

    // Reload
    public void Reload()
    {
        currentAmmo = data.maxAmmo;
        Debug.Log($"Reloaded {data.weaponName}");
    }

    // Initialize
    private void Start()
    {
        if (data != null)
        {
            currentAmmo = data.maxAmmo;
        }
    }
}