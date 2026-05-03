using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("XP Settings")]
    public int currentXP = 0;
    public int currentLevel = 1;
    public float xpMultiplier = 1.5f;
    public int baseXPToLevel = 20;

    [Header("Money")]
    public int currentMoney = 0;



    public int XPToNextLevel()
    {
        return Mathf.RoundToInt(baseXPToLevel * Mathf.Pow(xpMultiplier, currentLevel));
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        Debug.Log("XP: " + currentXP + "/" + XPToNextLevel());

        while (currentXP >= XPToNextLevel())
        {
            currentXP -= XPToNextLevel();
            LevelUp();
        }
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        Debug.Log("Money: $" + currentMoney);
    }

    private void LevelUp()
    {
        currentLevel++;
        Debug.Log("LEVEL UP! Now level " + currentLevel);
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}