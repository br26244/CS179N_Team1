using UnityEngine;

public class MoneyDrop
{
    public enum DropRarity { Common, Uncommon, Rare }

    public static int GetMoneyDrop()
    {
        // Roll rarity: 60% common, 30% uncommon, 10% rare
        float roll = Random.value;

        DropRarity rarity;
        if (roll < 0.60f)
            rarity = DropRarity.Common;
        else if (roll < 0.90f)
            rarity = DropRarity.Uncommon;
        else
            rarity = DropRarity.Rare;

        int amount = rarity switch
        {
            DropRarity.Common   => Random.Range(40, 69),
            DropRarity.Uncommon => Random.Range(10, 39),
            DropRarity.Rare     => Random.Range(70, 101),
            _ => 0
        };

        Debug.Log("Drop rarity: " + rarity + " | Amount: $" + amount);
        return amount;
    }
}