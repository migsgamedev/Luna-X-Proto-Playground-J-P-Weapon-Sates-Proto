using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private float damage = 10f;

    [Header("Effects")]
    [SerializeField] private GameObject impactEffect;
    [SerializeField] private float lifetime = 2f;

    [Header("Visual")]
    [SerializeField] private TrailRenderer trailRenderer;

    private void Start()
    {
        // Auto-destroy after lifetime
        Destroy(gameObject, lifetime);

        // Optional: Add trail effect
        if (trailRenderer != null)
            trailRenderer.enabled = true;
    }

    public void SetDamage(float newDamage) => damage = newDamage;
    public void SetSpeed(float speed)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore certain tags
        if (other.CompareTag("Player") ||
            other.CompareTag("WeaponPickup") ||
            other.CompareTag("Projectile"))
            return;

        // Apply damage
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            Debug.Log($"Hit {other.name} for {damage} damage");
        }

        // Spawn impact effect
        if (impactEffect != null)
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
        }

        // Destroy projectile
        Destroy(gameObject);
    }
}