using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject weaponObject;
    [SerializeField] private Transform weaponHolster;
    [SerializeField] private Transform weaponHand;
    [SerializeField] private Animator animator;

    [Header("Attack Settings")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private float cooldown = 0.25f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private int maxComboHits = 3;

    [Header("Holster Offset")]
    [SerializeField] private Vector3 holsterPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 holsterRotationOffset = Vector3.zero;

    [Header("Hand Offset")]
    [SerializeField] private Vector3 handPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 handRotationOffset = Vector3.zero;

    [Header("UI")]
    [SerializeField] private UnityEngine.UI.Image attackBarFill;

    private HitDetection hitDetection;
    private TrailRenderer trailRenderer;

    private bool isAttacking = false;
    private bool canQueueCombo = false;
    private bool comboQueued = false;
    private movementBeta movement;

    private int currentComboHit = 0;
    private float cooldownTimer = 0f;

 

    void Start(){
            animator = GetComponent<Animator>();
            movement = GetComponent<movementBeta>();

        if (weaponObject != null){
            hitDetection = weaponObject.GetComponent<HitDetection>();
            trailRenderer = weaponObject.GetComponent<TrailRenderer>();

            if (trailRenderer != null)
                trailRenderer.emitting = false;
        }

        AttachToHolster();
    }

    void Update(){
        if (cooldownTimer > 0f){
            cooldownTimer -= Time.deltaTime;
        }
           
            
            // Update attack bar UI
        if (attackBarFill != null)
    {
        if (cooldownTimer > 0f)
        {
            attackBarFill.fillAmount = 1f - (cooldownTimer / cooldown);
        }
        else
        {
            attackBarFill.fillAmount = 1f;
        }
        attackBarFill.color = Color.yellow;
    }

        

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame){
            HandleAttackInput();

        }
        if(isAttacking){
            movement.SetMovementLock(true);
        }

        // Failsafe in case recovery event is missed
        if (isAttacking && animator != null){
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Slash1") && state.normalizedTime >= 1f && !animator.IsInTransition(0)){
                EndAttackSequence();
            }
        }
    }

    private void HandleAttackInput(){
        if (!isAttacking){
            if (cooldownTimer <= 0f)
                StartFirstAttack();

            return;
        }

        // Only queue before the peak frame
        if (canQueueCombo && currentComboHit < maxComboHits)
        {
            comboQueued = true;
        }
    }

    private void StartFirstAttack()
    {
        isAttacking = true;
        canQueueCombo = true;
        comboQueued = false;
        currentComboHit = 1;

        AttachToHand();
        StartSlashUsingTrigger();
        EnableWeaponEffects();
    }

    private void StartNextComboAttack()
    {
        currentComboHit++;
        canQueueCombo = true;
        comboQueued = false;

        AttachToHand();

        // Important:
        // For chained hits, restart the same state directly.
        // Do NOT set the trigger again here.
        if (animator != null)
            animator.Play("Slash1", 0, 0f);

        EnableWeaponEffects();
    }

    private void StartSlashUsingTrigger()
    {
        if (animator == null) return;

        // Clear any old trigger so it cannot cause an unwanted extra swing later
        animator.ResetTrigger("Slash1");
        animator.SetTrigger("Slash1");
    }

    private void EnableWeaponEffects()
    {
        if (trailRenderer != null)
            trailRenderer.emitting = true;

        if (hitDetection != null)
            hitDetection.Activate(damage);
    }

    private void DisableWeaponEffects()
    {
        if (trailRenderer != null)
        {
            trailRenderer.emitting = false;
            trailRenderer.Clear();
        }

        if (hitDetection != null)
            hitDetection.Deactivate();
    }

    private void AttachToHolster()
    {
        if (weaponObject == null || weaponHolster == null) return;

        weaponObject.transform.SetParent(weaponHolster);
        weaponObject.transform.localPosition = holsterPositionOffset;
        weaponObject.transform.localRotation = Quaternion.Euler(holsterRotationOffset);
    }

    private void AttachToHand()
    {
        if (weaponObject == null || weaponHand == null) return;

        weaponObject.transform.SetParent(weaponHand);
        weaponObject.transform.localPosition = handPositionOffset;
        weaponObject.transform.localRotation = Quaternion.Euler(handRotationOffset);
    }

    // Animation event placed at slash peak frame
    public void OnSlashHitFrame()
    {
        DisableWeaponEffects();

        bool shouldChain = comboQueued && currentComboHit < maxComboHits;

        // Close the combo input window for this swing
        canQueueCombo = false;
        comboQueued = false;

        if (shouldChain)
        {
            StartNextComboAttack();
        }
    }

    // Animation event placed at the final recovery frame
    public void OnRecoveryFinished()
    {
        // If no new attack was started, finish completely
        if (isAttacking && !canQueueCombo)
        {
            EndAttackSequence();
        }
    }

    private void EndAttackSequence()
    {
        DisableWeaponEffects();

        isAttacking = false;
        canQueueCombo = false;
        comboQueued = false;
        currentComboHit = 0;
        cooldownTimer = cooldown;
        movement.SetMovementLock(false);

        // Clear trigger so it cannot retrigger one more attack
        if (animator != null)
            animator.ResetTrigger("Slash1");

        AttachToHolster();
    }
}