using UnityEngine;

// Single  = one pellet, one press (pistol)
// Auto    = hold to fire continuously (AR)
// Burst   = N shots per press with burstDelay between (burst rifle)
// Spread  = pelletsPerShot pellets simultaneously per press (shotgun)
public enum FireMode { Single, Auto, Burst, Spread }

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapons/WeaponData")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName;
    public Sprite icon;
    public int cost;

    [Header("Fire Config")]
    public FireMode fireMode = FireMode.Single;
    public int pelletsPerShot = 1;
    public float spreadAngle = 0f;
    public float shotDelay = 0.5f;
    public int burstCount = 3;
    public float burstDelay = 0.1f;
    public float range = 5f;

    [Header("Projectile")]
    public GameObject bulletPrefab;
    public float bulletDamage = 10f;
    public float bulletSpeed = 20f;
    public float bulletLifeTime = 3f;

    [Header("Effects")]
    public ParticleSystem bloodEffectPrefab;
    public ParticleSystem sparkEffectPrefab;

    [Header("Audio")]
    public AudioClip shootSound;

    [Header("Model")]
    public GameObject modelPrefab;
    public string muzzleName = "Muzzle";

    [Header("Animation")]
    public AnimatorOverrideController animatorOverride;

    [Header("Hand Placement")]
    public Vector3 handPositionOffset;
    public Vector3 handRotationOffset;

    [Header("Model Preview")]
    public Vector3 previewPositionOffset = Vector3.zero;
    public Vector3 previewScale = new Vector3(5f, 10f, 10f);
}
