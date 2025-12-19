using UnityEngine;

public interface IDamageable
{
    // Required method - anything that can take damage implements this
    void TakeDamage(float damage);

    // Optional properties/methods
    float CurrentHealth { get; }
    float MaxHealth { get; }
    bool IsDead { get; }
}


