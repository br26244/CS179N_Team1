using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<WeaponData> ownedWeapons = new();
    public List<WeaponData> activeLoadout = new();

    private PlayerStats playerStats;
 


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

    void Start()
    {
        playerStats = PlayerStats.Instance;
    }

    public bool BuyWeapon(WeaponData weapon)
    {
        if (weapon == null)
            return false;

        if (playerStats == null)
            return false;

        if (playerStats.currentMoney < weapon.cost)
            return false;

        if (ownedWeapons.Contains(weapon))
            return false;

        playerStats.currentMoney -= weapon.cost;
        ownedWeapons.Add(weapon);

        return true;
    }

    public void SetActiveWeapon(int slot, WeaponData weapon)
    {
        if (!ownedWeapons.Contains(weapon))
            return;

        while (activeLoadout.Count <= slot)
            activeLoadout.Add(null);

        activeLoadout[slot] = weapon;
    }

}
