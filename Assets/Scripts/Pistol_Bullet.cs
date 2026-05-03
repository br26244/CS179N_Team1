using UnityEngine;

public class Pistol_Bullet : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float speed = 20f;
    [SerializeField] private float spreadAmount = 0.1f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private ParticleSystem bloodEffect;
    [SerializeField] private GameObject sparkEffect;

    private Rigidbody rb;

void Start()
{
    rb = GetComponent<Rigidbody>();

    if (rb == null){
        return;
    }

    rb.useGravity = false;

    Vector3 shootDir = transform.forward;
    shootDir += Random.insideUnitSphere * spreadAmount;
    shootDir.Normalize();

    rb.linearVelocity = shootDir * speed;
    Destroy(gameObject, lifeTime);
}

    void OnCollisionEnter(Collision collision)
    {
        int hitLayer = collision.gameObject.layer;

        if (hitLayer == LayerMask.NameToLayer("Player") ||
            hitLayer == LayerMask.NameToLayer("Weapon") ||
            hitLayer == LayerMask.NameToLayer("Triggerzone"))
        {
            return;
        }

        ContactPoint contact = collision.contacts[0];

        SpawnImpact(hitLayer, contact);

        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();
        if (enemy != null)
            enemy.TakeDamage(damage);

        Destroy(gameObject);
    }

    void SpawnImpact(int hitLayer, ContactPoint contact)
    {
        Vector3 position = contact.point;
        Quaternion rotation = Quaternion.LookRotation(contact.normal);

        if (hitLayer == LayerMask.NameToLayer("HumanEnemy")){
            if (bloodEffect != null){
                Instantiate(bloodEffect, position, rotation);
                
            }
        }
        else if (hitLayer == LayerMask.NameToLayer("MachineEnemy")){
            if (sparkEffect != null){
                Instantiate(sparkEffect, position, rotation);
            }
        }
        
    }
}