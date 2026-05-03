using UnityEngine;

public class HitDetection : MonoBehaviour
{
    private float damage;
    private LayerMask enemyLayer;
    private bool isActive = false;
    [SerializeField]
    private SparkEffect sparks;
    private bool hasHitThisSwing = false;

    void Start()
    {
        Collider swordCollider = GetComponent<Collider>();
        if (swordCollider != null)
        {
            swordCollider.enabled = false;
        }
    }

    public void Activate(float damageAmount)
    {
        damage = damageAmount;
        enemyLayer = LayerMask.GetMask("HumanEnemy", "MachineEnemy");
        isActive = true;
        hasHitThisSwing = false; // reset so each swing can hit once
    }

    public void Deactivate()
    {
        isActive = false;
        hasHitThisSwing = false;
    }

    void Update()
    {

        if (!isActive || hasHitThisSwing) return;

        // Check for enemies overlapping the sword collider
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            0.5f, // adjust to match sword size
            enemyLayer
        );

    foreach (Collider hit in hits){
    hasHitThisSwing = true;

    hit.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

    if (sparks != null)
    {
        // Get the exact point on the enemy surface closest to the sword
        Vector3 hitPoint = hit.ClosestPoint(transform.position);
        
        // Normal points outward from the enemy surface
        Vector3 hitNormal = (hitPoint - hit.transform.position).normalized;
        
        // Move spark effect to hit point before playing
        sparks.transform.position = hitPoint;
        sparks.SpawnSparks(hitPoint, hitNormal, hit.gameObject.layer);
    }

    break;
    }
    }
}