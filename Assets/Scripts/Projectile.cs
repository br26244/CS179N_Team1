using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float damage;
    private float speed;
    private float lifeTime;
    private ParticleSystem bloodEffect;
    private ParticleSystem sparkEffect;

    private Rigidbody rb;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    // Called by WeaponController immediately after Instantiate.
    // Spawn rotation already encodes spread direction, so we fire straight forward.
    public void Init(float damage, float speed, float lifeTime,
                     ParticleSystem bloodEffect, ParticleSystem sparkEffect)
    {
        this.damage      = damage;
        this.speed       = speed;
        this.lifeTime    = lifeTime;
        this.bloodEffect = bloodEffect;
        this.sparkEffect = sparkEffect;

        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        if (collision.gameObject.GetComponent<Projectile>() != null) return;

        int hitLayer = collision.gameObject.layer;

        if (hitLayer == LayerMask.NameToLayer("Player")      ||
            hitLayer == LayerMask.NameToLayer("Weapon")      ||
            hitLayer == LayerMask.NameToLayer("Triggerzone"))
            return;

        hasHit = true;

        ContactPoint contact = collision.contacts[0];
        SpawnImpact(hitLayer, contact);

        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();
        if (enemy != null)
            enemy.TakeDamage(damage);

        Destroy(gameObject);
    }

    void SpawnImpact(int hitLayer, ContactPoint contact)
    {
        Vector3    pos = contact.point;
        Quaternion rot = Quaternion.LookRotation(contact.normal);

        if (hitLayer == LayerMask.NameToLayer("HumanEnemy"))
        {
            if (bloodEffect != null)
                SpawnAndAutoDestroy(bloodEffect, pos, rot);
        }
        else if (hitLayer == LayerMask.NameToLayer("MachineEnemy"))
        {
            if (sparkEffect != null)
                SpawnAndAutoDestroy(sparkEffect, pos, rot);
        }
    }

    void SpawnAndAutoDestroy(ParticleSystem prefab, Vector3 pos, Quaternion rot)
    {
        ParticleSystem ps = Instantiate(prefab, pos, rot);
        Destroy(ps.gameObject, 3f);
    }
}
