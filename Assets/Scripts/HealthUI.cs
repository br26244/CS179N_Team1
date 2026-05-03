using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Health")]
    public PlayerHealth playerHealth;
    public TextMeshProUGUI healthText;
    public Image healthBarFill;

    [Header("XP and Level")]
    public PlayerStats playerStats;
    public Image xpBarFill;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI moneyText;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            //playerStats = player.GetComponent<PlayerStats>();
        }
        else
        {
            Debug.LogError("No Player tag found!");
        }

        playerStats = PlayerStats.Instance;


    }

    void Update()
    {
        if (playerHealth == null || playerStats == null) return;
        if (healthText == null || healthBarFill == null) return;
        if (xpBarFill == null || levelText == null || moneyText == null) return;

        // Health
        healthText.text = "HP " + playerHealth.currentHealth;
        float healthFill = (float)playerHealth.currentHealth / playerHealth.maxHealth;
        healthBarFill.fillAmount = healthFill;

        if (playerHealth.currentHealth <= 40)
        {
            healthText.color = Color.red;
            healthBarFill.color = Color.red;
        }
        else
        {
            healthText.color = Color.green;
            healthBarFill.color = Color.green;
        }

        // XP bar
        int xpNeeded = playerStats.XPToNextLevel();
        float xpFill = xpNeeded > 0 ? (float)playerStats.currentXP / xpNeeded : 1f;
        xpBarFill.fillAmount = xpFill;

        // Level and money
        levelText.text = "LVL " + playerStats.currentLevel;
        moneyText.text = "$" + playerStats.currentMoney;
    }
}