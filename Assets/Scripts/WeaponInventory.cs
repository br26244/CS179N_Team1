using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private float scrollCooldown = 0.15f;

    private int equippedIndex = -1;
    private float lastScrollTime = -1f;

    private static readonly Key[] digitKeys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5,
        Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };

    // Reads active weapons from the permanent inventory manager
    public IReadOnlyList<WeaponData> ActiveWeapons
        => InventoryManager.Instance.activeLoadout;

    // Current equipped weapon
    public WeaponData EquippedWeapon
        => equippedIndex >= 0 && equippedIndex < ActiveWeapons.Count
            ? ActiveWeapons[equippedIndex]
            : null;

    // Event for WeaponController to listen to
    public event Action<WeaponData> OnWeaponEquipped;

    void Start()
    {
        // Equip first active weapon automatically
        if (ActiveWeapons.Count > 0)
        {
            Equip(0);
        }
    }

    void Update()
    {
        if (ActiveWeapons.Count <= 1)
            return;

        HandleScrollSwitch();
        HandleNumberKeySwitch();
    }

    // ─────────────────────────────────────
    // Equip Functions
    // ─────────────────────────────────────

    public void Equip(int index)
    {
        if (index < 0 || index >= ActiveWeapons.Count)
            return;

        if (ActiveWeapons[index] == null)
            return;

        equippedIndex = index;

        OnWeaponEquipped?.Invoke(ActiveWeapons[equippedIndex]);
    }

    public void EquipNext()
    {
        if (ActiveWeapons.Count == 0)
            return;

        int nextIndex = (equippedIndex + 1) % ActiveWeapons.Count;
        Equip(nextIndex);
    }

    public void EquipPrev()
    {
        if (ActiveWeapons.Count == 0)
            return;

        int prevIndex = (equippedIndex - 1 + ActiveWeapons.Count) % ActiveWeapons.Count;
        Equip(prevIndex);
    }

    // ─────────────────────────────────────
    // Input Handling
    // ─────────────────────────────────────

    void HandleScrollSwitch()
    {
        if (Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.y.ReadValue();

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        if (Time.time - lastScrollTime < scrollCooldown)
            return;

        lastScrollTime = Time.time;

        if (scroll > 0f)
            EquipNext();
        else
            EquipPrev();
    }

    void HandleNumberKeySwitch()
    {
        if (Keyboard.current == null)
            return;

        int limit = Mathf.Min(ActiveWeapons.Count, digitKeys.Length);

        for (int i = 0; i < limit; i++)
        {
            if (Keyboard.current[digitKeys[i]].wasPressedThisFrame)
            {
                Equip(i);
            }
        }
    }
    
}
