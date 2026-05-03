using UnityEngine;

public class SpellProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float initialRadius = 0.3f;
    [SerializeField] private float explosionRadius = 2f;
    [SerializeField] private float explosionDuration = 0.5f;
    [SerializeField] private float damagePerSecond = 20f;

    private SphereCollider col;
    private LayerMask enemyLayer;
    private float distanceTraveled = 0f;
    private float lifetimeTimer;
    private bool exploding = false;
    private float explodeTimer = 0f;

    void Awake()
    {
        col = GetComponent<SphereCollider>();
        if (col == null)
            col = gameObject.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = initialRadius;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        enemyLayer = LayerMask.GetMask("HumanEnemy", "MachineEnemy");
    }

    public void Initialize(Collider playerCollider)
    {
        lifetimeTimer = lifetime;

        if (playerCollider != null)
            Physics.IgnoreCollision(col, playerCollider);
    }

    void Update()
    {
        if (exploding)
        {
            explodeTimer -= Time.deltaTime;
            if (explodeTimer <= 0f)
                Destroy(gameObject);
            return;
        }

        lifetimeTimer -= Time.deltaTime;
        if (lifetimeTimer <= 0f)
        {
            Explode();
            return;
        }

        float step = speed * Time.deltaTime;
        transform.position += transform.forward * step;
        distanceTraveled += step;

        if (distanceTraveled >= maxDistance)
            Explode();
    }

    void OnTriggerStay(Collider other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer.value) == 0) return;

        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        if (enemy != null)
            enemy.TakeDamage(damagePerSecond * Time.fixedDeltaTime);
    }

    private void Explode()
    {
        exploding = true;
        explodeTimer = explosionDuration;
        col.radius = explosionRadius;
    }
}
