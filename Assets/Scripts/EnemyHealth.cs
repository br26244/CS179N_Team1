using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public float health = 250;
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private int flashCount = 5;
    [SerializeField] private Material whiteMaterial;
    private EnemyData enemyData;
    private Animator animator;
    private Renderer[] renderers;
    private Material[][] originalMaterials;

    public void Init(EnemyData data) => enemyData = data;

    private void Start()
    {
        animator = GetComponent<Animator>();
        renderers = GetComponentsInChildren<Renderer>();

        originalMaterials = new Material[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
            originalMaterials[i] = renderers[i].materials;
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        Debug.Log("Enemy hit for " + amount + " damage. Remaining health: " + health);
        animator.SetTrigger("Hit");
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        /*
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            PlayerStats playerStats = player.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.AddXP(xpReward);
                playerStats.AddMoney(MoneyDrop.GetMoneyDrop());
            }
        }
        */

        PlayerStats playerStats = PlayerStats.Instance;

        if (playerStats != null && enemyData != null)
        {
            playerStats.AddXP(enemyData.xpReward);
            playerStats.AddMoney(enemyData.RollMoney());
        }

        animator.SetBool("Die", true);
        GetComponent<Collider>().enabled = false;
    }

    public void StartDeathFlash()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetWhiteFlash(true);
            yield return new WaitForSeconds(flashDuration);
            SetWhiteFlash(false);
            yield return new WaitForSeconds(flashDuration);
        }

        Destroy(gameObject);
    }

    private void SetWhiteFlash(bool on)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (on)
            {
                Material[] whiteMats = new Material[originalMaterials[i].Length];
                for (int j = 0; j < whiteMats.Length; j++)
                    whiteMats[j] = whiteMaterial;
                renderers[i].materials = whiteMats;
            }
            else
            {
                renderers[i].materials = originalMaterials[i];
            }
        }
    }
}