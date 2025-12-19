using System.Collections;
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    [Header("Weapon Slots")]
    [SerializeField] private Weapon primaryWeapon;    // Changed from BaseWeapon
    [SerializeField] private Weapon secondaryWeapon;  // Changed from BaseWeapon

    [Header("Input Reference")]
    [SerializeField] private GatherInput inputController;

    [Header("Event Channels")]
    [SerializeField] private WeaponEventChannel weaponEventChannel;

    [Header("Reload Settings")]
    [SerializeField] private float reloadTime = 1.0f;

    [Header("Player Visuals")]
    [SerializeField] private SpriteRenderer armsWeaponRenderer;

    [Header("Arms+Weapon Sprites")]
    [SerializeField] private Sprite armsHandgunSprite;
    [SerializeField] private Sprite armsMachinegunSprite;
    [SerializeField] private Sprite armsShotgunSprite;

    [Header("Muzzle Points")]
    [SerializeField] private Transform handgunMuzzlePoint;
    [SerializeField] private Transform machinegunMuzzlePoint;
    [SerializeField] private Transform shotgunMuzzlePoint;

    // Changed from BaseWeapon to Weapon
    private Weapon currentWeapon;
    private Weapon weaponToPickup;

    private bool canPickupWeapon = false;
    private bool isReloading = false;
    private Coroutine reloadCoroutine;

    public bool IsReloading => isReloading;
    public float ReloadProgress { get; private set; }

    void Start()
    {
        Debug.Log("=== GAME STARTING ===");

        Debug.Log("=== GAME STARTING ===");

        // Check input controller
        if (inputController == null)
        {
            Debug.LogWarning("InputController is null, searching...");
            inputController = GetComponent<GatherInput>();
            Debug.Log($"Found GatherInput: {inputController != null}");
        }

        if (inputController != null)
        {
            Debug.Log($"InputController name: {inputController.name}");
            Debug.Log($"InputController enabled: {inputController.enabled}");
            Debug.Log($"GameObject active: {inputController.gameObject.activeInHierarchy}");
        }
        else
        {
            Debug.LogError("❌ NO GATHERINPUT COMPONENT FOUND!");
        }

        // STEP 1: Check primary weapon
        if (primaryWeapon == null)
        {
            Debug.LogError("ERROR: Primary weapon is NULL!");
            Debug.Log("SOLUTION: In the Inspector, drag the Handgun GameObject into the 'Primary Weapon' slot.");
            return; // Stop here - can't continue without weapon
        }

        // STEP 2: Check if weapon has data
        if (primaryWeapon.Data == null)
        {
            Debug.LogError("ERROR: Handgun has no WeaponData!");
            Debug.Log("SOLUTION: Select the Handgun GameObject, and in Weapon component, assign a WeaponData asset.");
            return;
        }

        // STEP 3: Check arms renderer
        if (armsWeaponRenderer == null)
        {
            Debug.LogError("ERROR: Arms Weapon Renderer is NULL!");
            Debug.Log("SOLUTION: Drag the 'Arms Weapon Renderer' GameObject's SpriteRenderer into the slot.");
            return;
        }

        // STEP 4: Check arms sprite
        if (armsHandgunSprite == null)
        {
            Debug.LogError("ERROR: No handgun sprite!");
            Debug.Log("SOLUTION: Assign an arms_handgun.png sprite to 'Arms Handgun Sprite' slot.");
            return;
        }

        // STEP 5: Everything OK - equip weapon
        Debug.Log("All checks passed! Equipping weapon...");
        primaryWeapon.OnEquip();
        currentWeapon = primaryWeapon;

        // STEP 6: Show arms
        armsWeaponRenderer.sprite = armsHandgunSprite;

        Debug.Log($"SUCCESS! Player now has: {primaryWeapon.Data.weaponName}");
    }


    void Update()
    {
        Debug.Log($"🔄 UPDATE FRAME {Time.frameCount} - Time: {Time.time}");
        HandleShooting();
        HandleContextAction();
        UpdateWeaponFiring();
    }

    private void HandleShooting()
    {
        // Handle projectile weapons (single shot on press)
        if (inputController.shootPressed && currentWeapon != null && !isReloading)
        {
            if (currentWeapon.Data.IsProjectileWeapon && currentWeapon.CanShoot())
            {
                currentWeapon.Shoot();
                OnWeaponFired();
            }
        }

        // Handle stream weapons
        if (currentWeapon != null && currentWeapon.Data.IsStreamWeapon && !isReloading)
        {
            if (inputController.shootPressed)
            {
                currentWeapon.StartFiring();
            }
            else if (!inputController.shootHeld && currentWeapon.IsFiring)
            {
                currentWeapon.StopFiring();
            }
        }
    }

    private void UpdateWeaponFiring()
    {
        if (currentWeapon != null && currentWeapon.IsFiring && !isReloading)
        {
            currentWeapon.UpdateFiring();

            if (currentWeapon.CanShoot())
            {
                OnWeaponFired();
            }
        }
    }

    private void OnWeaponFired()
    {
        if (weaponEventChannel != null)
            weaponEventChannel.RaiseWeaponFired(currentWeapon.Data);

        // Check if primary weapon needs reload
        if (currentWeapon == primaryWeapon && currentWeapon.CurrentAmmo <= 0)
        {
            StartReload();
        }

        // Check if secondary weapon is empty
        if (currentWeapon == secondaryWeapon && currentWeapon.CurrentAmmo <= 0)
        {
            SwitchToPrimaryWeapon();
            Debug.Log("Secondary weapon empty! Switching to primary.");
        }
    }

    private void HandleContextAction()
    {
        if (inputController.contextPressed)
        {
            Debug.Log($"🎮 CONTEXT BUTTON PRESSED!");
            Debug.Log($"   Can pickup: {canPickupWeapon}");
            Debug.Log($"   Weapon to pickup: {weaponToPickup?.name ?? "None"}");
            Debug.Log($"   Secondary weapon: {secondaryWeapon?.name ?? "None"}");
        }

        if (inputController.contextPressed)
        {
            if (canPickupWeapon && weaponToPickup != null)
            {
                Debug.Log($"🎯 PICKING UP WEAPON: {weaponToPickup.name}");
                PickupWeapon(weaponToPickup);
            }
            else if (secondaryWeapon != null)
            {
                Debug.Log($"🔄 SWITCHING WEAPONS");
                ToggleWeaponSwitch();
            }
            else
            {
                Debug.Log($"⚠️ Context pressed but nothing to do");
            }
        }
    }

    private void ToggleWeaponSwitch()
    {
        if (currentWeapon == primaryWeapon && secondaryWeapon != null)
        {
            SwitchToSecondaryWeapon();
        }
        else if (currentWeapon == secondaryWeapon)
        {
            SwitchToPrimaryWeapon();
        }
    }

    private void SwitchToPrimaryWeapon()
    {
        if (secondaryWeapon != null)
        {
            secondaryWeapon.OnUnequip();
            secondaryWeapon.StopFiring();
        }

        primaryWeapon.OnEquip();
        currentWeapon = primaryWeapon;
        UpdateArmsWeaponSprite(primaryWeapon.Data.weaponType);
    }

    private void SwitchToSecondaryWeapon()
    {
        primaryWeapon.OnUnequip();
        primaryWeapon.StopFiring();

        secondaryWeapon.OnEquip();
        currentWeapon = secondaryWeapon;
        UpdateArmsWeaponSprite(secondaryWeapon.Data.weaponType);
    }

    public void StartReload()
    {
        if (!isReloading && currentWeapon == primaryWeapon &&
            currentWeapon.CurrentAmmo < currentWeapon.Data.maxAmmo)
        {
            if (currentWeapon.IsFiring)
            {
                currentWeapon.StopFiring();
            }

            if (reloadCoroutine != null)
                StopCoroutine(reloadCoroutine);

            reloadCoroutine = StartCoroutine(ReloadCoroutine());
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        ReloadProgress = 0f;

        if (weaponEventChannel != null)
            weaponEventChannel.RaiseWeaponReloadStarted(primaryWeapon.Data);

        float timer = 0f;
        while (timer < reloadTime)
        {
            timer += Time.deltaTime;
            ReloadProgress = timer / reloadTime;

            if (weaponEventChannel != null)
                weaponEventChannel.RaiseWeaponReloadProgress(primaryWeapon.Data, ReloadProgress);

            yield return null;
        }

        primaryWeapon.Reload();
        isReloading = false;

        if (weaponEventChannel != null)
            weaponEventChannel.RaiseWeaponReloaded(primaryWeapon.Data);
    }

    private void PickupWeapon(Weapon newWeapon)
    {
        Debug.Log($"🔄 STARTING PICKUP PROCESS");
        Debug.Log($"   New weapon: {newWeapon.name}");
        Debug.Log($"   Current secondary: {secondaryWeapon?.name ?? "None"}");

        if (secondaryWeapon != null)
        {
            Debug.Log($"🗑️ Dropping old secondary weapon");
            DropSecondaryWeapon();
        }

        secondaryWeapon = newWeapon;
        Debug.Log($"✅ Secondary weapon set to: {secondaryWeapon.name}");

        // Hide pickup sprite
        SpriteRenderer pickupRenderer = secondaryWeapon.GetComponent<SpriteRenderer>();
        if (pickupRenderer != null)
        {
            Debug.Log($"👁️ Hiding pickup sprite");
            pickupRenderer.enabled = false;
        }
          

        // Parent to player
        secondaryWeapon.transform.SetParent(transform.Find("WeaponHolder") ?? transform);
        secondaryWeapon.transform.localPosition = Vector3.zero;

        // Disable the collider so we don't keep picking it up
        Collider2D weaponCollider = secondaryWeapon.GetComponent<Collider2D>();
        if (weaponCollider != null)
        {
            Debug.Log($"🚫 Disabling pickup collider");
            weaponCollider.enabled = false;
        }

        // Update visuals
        Debug.Log($"🎨 Updating arms sprite to: {secondaryWeapon.Data.weaponType}");
        UpdateArmsWeaponSprite(secondaryWeapon.Data.weaponType);

        // Auto-switch to new weapon
        if (currentWeapon == primaryWeapon)
        {
            Debug.Log($"🔀 Auto-switching to new weapon");
            SwitchToSecondaryWeapon();
        }

        weaponEventChannel?.RaiseWeaponPickedUp(secondaryWeapon.Data);
        weaponToPickup = null;
        canPickupWeapon = false;
    }

    private void UpdateArmsWeaponSprite(WeaponType weaponType)
    {
        Debug.Log($"Updating arms sprite for: {weaponType}");

        if (armsWeaponRenderer == null)
        {
            Debug.LogError("❌ armsWeaponRenderer is null in UpdateArmsWeaponSprite!");
            return;
        }

        // Change the player's arms sprite to show the equipped weapon
        switch (weaponType)
        {
            case WeaponType.Handgun:
                if (armsHandgunSprite == null)
                {
                    Debug.LogError("❌ armsHandgunSprite is null!");
                    // Create placeholder
                    CreatePlaceholderSprite(Color.red);
                    return;
                }
                armsWeaponRenderer.sprite = armsHandgunSprite;
                Debug.Log($"✅ Set arms to handgun sprite: {armsHandgunSprite.name}");
                break;

            case WeaponType.MachineGun:
                armsWeaponRenderer.sprite = armsMachinegunSprite;
                break;

            case WeaponType.Shotgun:
                armsWeaponRenderer.sprite = armsShotgunSprite;
                break;

            default:
                Debug.LogWarning($"Unknown weapon type: {weaponType}");
                break;
        }
    }


    private void CreatePlaceholderSprite(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        armsWeaponRenderer.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        armsWeaponRenderer.transform.localScale = new Vector3(0.5f, 1f, 1f);
        Debug.Log($"⚠️ Created {color} placeholder for arms");
    }
    private void DropSecondaryWeapon()
    {
        if (secondaryWeapon != null)
        {
            if (currentWeapon == secondaryWeapon)
                SwitchToPrimaryWeapon();

            // Show pickup sprite again
            SpriteRenderer pickupRenderer = secondaryWeapon.GetComponent<SpriteRenderer>();
            if (pickupRenderer != null)
                pickupRenderer.enabled = true;

            secondaryWeapon.transform.SetParent(null);

            Collider2D weaponCollider = secondaryWeapon.GetComponent<Collider2D>();
            if (weaponCollider != null)
                weaponCollider.enabled = true;

            secondaryWeapon = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"➡️ ENTERED TRIGGER: {other.name}");
        Debug.Log($"   Tag: {other.tag}");
        Debug.Log($"   Position: {other.transform.position}");

        if (other.CompareTag("WeaponPickup"))
        {
            Debug.Log($"✅ FOUND WEAPON PICKUP!");
            Weapon weapon = other.GetComponent<Weapon>();  // Changed from BaseWeapon
            if (weapon != null)
            {
                weaponToPickup = weapon;
                canPickupWeapon = true;
                Debug.Log($"🎯 Ready to pickup: {weapon.Data?.weaponName}");
                Debug.Log($"   Weapon position: {weapon.transform.position}");
            }
            else
            {
                Debug.LogError($"❌ {other.name} has no Weapon component!");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"⬅️ EXITED TRIGGER: {other.name}");
        if (other.CompareTag("WeaponPickup"))
        {
            weaponToPickup = null;
            canPickupWeapon = false;
            Debug.Log($"📭 No longer can pickup weapon");
        }
    }
}