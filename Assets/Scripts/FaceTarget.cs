using UnityEngine;
using UnityEngine.InputSystem;

public class FaceLockedTarget : MonoBehaviour
{
    [SerializeField] 
    private float turnSpeed = 10f;
    [SerializeField]
    private Transform spellHandMuzzle;

    private bool wasAiming = false;

    private LockOn lockOn;
    private WeaponController weaponController;
    private magic magicSystem;

    private movementBeta movement;

    void Start()
    {
        movement         = GetComponent<movementBeta>();
        lockOn           = GetComponent<LockOn>();
        weaponController = GetComponent<WeaponController>();
        magicSystem      = GetComponent<magic>();
    }

    void Update()
    {
        bool isAiming     = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        bool isMagicAiming = magicSystem != null && magicSystem.IsAiming && spellHandMuzzle != null;

        if (isAiming)
        {
            Transform activeMuzzle = weaponController?.ActiveMuzzle;
            if (activeMuzzle != null)
                FaceTargetWithMuzzle(activeMuzzle);
            else
                FaceTargetInstantly();
        }
        else if (isMagicAiming)
        {
            FaceTargetWithMuzzle(spellHandMuzzle);
        }

        if (isAiming && !wasAiming)
            movement.SetMovementLock(true);
        else if (!isAiming && wasAiming)
            movement.SetMovementLock(false);

        wasAiming = isAiming;
    }

    void FaceTargetInstantly(){
        if (lockOn == null || !lockOn.IsLockedOn || lockOn.LockedTarget == null)
            return;

        Vector3 direction = lockOn.LockedTarget.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(direction);
    }

    void FaceTargetWithMuzzle(Transform activeMuzzle){
        if(lockOn == null || !lockOn.IsLockedOn || lockOn.LockedTarget == null)
            return;

        if(activeMuzzle == null){
            FaceTargetInstantly();
            return;
        }

        Quaternion localMuzzleRot = Quaternion.Inverse(transform.rotation) * activeMuzzle.rotation;

        Vector3 localFireDir = localMuzzleRot * Vector3.forward;
        localFireDir.y = 0f;
        if(localFireDir.sqrMagnitude <= 0.001f)
            return;

        Vector3 desiredFireDir = lockOn.LockedTarget.position - activeMuzzle.position;
        desiredFireDir.y = 0f;
        if(desiredFireDir.sqrMagnitude <= 0.001f)
            return;

        float desiredWorldAngle = Mathf.Atan2(desiredFireDir.x, desiredFireDir.z) * Mathf.Rad2Deg;
        float localMuzzleAngle  = Mathf.Atan2(localFireDir.x,   localFireDir.z)   * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, desiredWorldAngle - localMuzzleAngle, 0f);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * turnSpeed
        );
    }

}