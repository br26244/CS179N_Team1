using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string     enemyName;
    public GameObject modelPrefab;

    [Header("Weapon")]
    public WeaponData weapon;
    public string     gunHandBoneName = "GunHand";

    [Header("Rewards")]
    public int xpReward  = 10;
    public int moneyMin  = 30;
    public int moneyMax  = 70;

    [Header("Stats")]
    public int   health = 100;
    public int   damage = 10;
    public int   range  = 5;
    public float attackChance= 0.75f;

    // Body range + weapon range combined; use for attack range checks.
    public float TotalRange => range + GunRange;
    // Weapon range alone; available for future AI logic (kiting, strafing, etc.).
    public float GunRange   => weapon != null ? weapon.range : 0f;

    [Header("Combat Time")]
    public float minAttackTime = 2f;
    public float maxAttackTime = 4f;
    public float attackCooldown  = 1f;

    [Header("Movement")]
    public float moveSpeed               = 3.5f;
    public float angularSpeed            = 360f;
    public float obstacleAvoidanceRadius = 0.5f;
    public float aimSpeed                = 300f;

    [Header("Patrol")]
    public float patrolRadius     = 10f;
    public float minIdleTime      = 1f;
    public float maxIdleTime      = 3f;
    public float arrivedThreshold = 0.5f;

    [Header("Detection")]
    public float     detectionRange = 15f;
    public LayerMask sightBlockMask;

    [Header("Chase")]
    public float lostDuration = 3f;

    public int RollMoney() => Random.Range(moneyMin, moneyMax + 1);
}
