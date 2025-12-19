using UnityEngine;

public enum WeaponBehavior { Projectile, Stream, Melee }

[CreateAssetMenu(menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Basic Info")]
    public string weaponName;
    public WeaponType weaponType;
    public WeaponBehavior weaponBehavior;

    [Header("Stats")]
    public int maxAmmo;
    public float fireRate;
    public float damage;

    [Header("Projectile Weapons")]
    public GameObject projectilePrefab;
    public float projectileSpeed;

    [Header("Raycast Weapons")]
    public float raycastRange = 10f;

    [Header("Melee Weapons")]
    public float meleeRange = 1.5f;

    [Header("Effects")]
    public AudioClip shootSound;
    public GameObject muzzleFlashPrefab;
    public Sprite weaponSprite; // UI icon
    public GameObject hitEffectPrefab;

    [Header("Layers")]
    public LayerMask hitLayers;

    // Helper properties
    public bool IsStreamWeapon => weaponBehavior == WeaponBehavior.Stream;
    public bool IsProjectileWeapon => weaponBehavior == WeaponBehavior.Projectile;
}