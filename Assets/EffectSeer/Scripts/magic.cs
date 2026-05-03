using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class SpellData
{
    public string spellName;
    public GameObject spellPrefab;
    public float castCooldown = 1f;
}

public class magic : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform standSpellHand;

    [Header("Spells")]
    [SerializeField] private SpellData[] spells;
    [SerializeField] private int currentSpellIndex = 0;

    private bool isAiming = false;
    private float cooldownTimer = 0f;
    private LockOn lockOn;
    private movementBeta movement;
    private Animator animator;

    public bool IsAiming => isAiming;
    public Transform SpellHand => standSpellHand;

    void Start()
    {
        lockOn = GetComponent<LockOn>();
        movement = GetComponent<movementBeta>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
                animator?.SetBool("SpellShoot", false);
        }

        bool ctrlHeld = Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed;

        if (ctrlHeld)
        {
            if (!isAiming)
            {
                isAiming = true;
                movement?.SetMovementLock(true);
                animator?.SetBool("SpellIdle", true);
            }

            if (Keyboard.current.fKey.wasPressedThisFrame && cooldownTimer <= 0f)
                Cast();
        }
        else
        {
            if (isAiming)
            {
                isAiming = false;
                movement?.SetMovementLock(false);
                animator?.SetBool("SpellIdle", false);
                animator?.SetBool("SpellShoot", false);
            }
        }
    }

    private void Cast()
    {
        if (spells == null || spells.Length == 0)  { Debug.LogWarning("[magic] Cast failed: spells array is empty or null"); return; }
        if (standSpellHand == null)                 { Debug.LogWarning("[magic] Cast failed: standSpellHand is not assigned"); return; }

        currentSpellIndex = Mathf.Clamp(currentSpellIndex, 0, spells.Length - 1);
        SpellData spell = spells[currentSpellIndex];

        if (spell.spellPrefab == null) { Debug.LogWarning("[magic] Cast failed: spellPrefab is not assigned on spell: " + spell.spellName); return; }

        Vector3 direction;
        if (lockOn != null && lockOn.IsLockedOn && lockOn.LockedTarget != null)
        {
            Collider targetCol = lockOn.LockedTarget.GetComponent<Collider>();
            Vector3 targetCenter = targetCol != null ? targetCol.bounds.center : lockOn.LockedTarget.position;
            direction = (targetCenter - standSpellHand.position).normalized;
        }
        else
        {
            direction = transform.forward;
        }

        GameObject proj = Instantiate(spell.spellPrefab, standSpellHand.position, Quaternion.LookRotation(direction));

        SpellProjectile sp = proj.GetComponent<SpellProjectile>();
        if (sp != null)
            sp.Initialize(GetComponent<Collider>());

        cooldownTimer = spell.castCooldown;
        animator?.SetBool("SpellShoot", true);
    }

    public void CycleSpell(int direction)
    {
        if (spells == null || spells.Length == 0) return;
        currentSpellIndex = (currentSpellIndex + direction + spells.Length) % spells.Length;
    }
}
