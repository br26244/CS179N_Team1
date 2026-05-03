using UnityEngine;
using UnityEngine.InputSystem;

public class Pistol : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private float shotDelay = 1.0f;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource shootAudio;
    [SerializeField] private Transform gunBarrel;
    [SerializeField] private GameObject gunObject;
    [SerializeField] private GameObject bulletPrefab;

    [Header("Hand Position")]
    [SerializeField] private Transform gunHand;
    [SerializeField] private Vector3 handPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 handRotationOffset = Vector3.zero;

    private Animator animator;
    private float nextTimeToShoot = 0f;
    private bool isDrawn = false;
    public bool IsDrawn => isDrawn;
    private movementBeta movement;
    private LockOn lockOn;

    void Start()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<movementBeta>();
        lockOn = GetComponent<LockOn>();
        animator.SetLayerWeight(1, 0f);
        // Hide gun immediately at start
        SetGunVisible(false);
    }

    void Update()
    {
        // Shift held — draw and aim
        if (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed){
            if (!isDrawn)
                DrawGun();

            // Shoot while aiming
            if (Keyboard.current.pKey.wasPressedThisFrame && Time.time >= nextTimeToShoot)
                Shoot();
        }
        else{
            // Shift released — holster
            if (isDrawn)
                HolsterGun();
        }
    }

    private void LateUpdate()
    {
        if (isDrawn && gunHand != null){
            gunObject.transform.position = gunHand.position + gunHand.TransformDirection(handPositionOffset);
            gunObject.transform.rotation = gunHand.rotation * Quaternion.Euler(handRotationOffset);


            if (lockOn != null && lockOn.IsLockedOn && lockOn.LockedTarget != null){
            // Get direction to target
                Vector3 directionToTarget = lockOn.LockedTarget.position - transform.position;

            // Get vertical angle
                float verticalAngle = Vector3.SignedAngle(
                    new Vector3(directionToTarget.x, 0f, directionToTarget.z),
                    directionToTarget,
                    transform.right
                );

            // Normalize to -1 to 1 range
                float aimY = Mathf.Clamp(verticalAngle / 90f, -1f, 1f);

            // Drive blend tree
                animator.SetFloat("AimX", 0f);
                animator.SetFloat("AimY", aimY);
            }
            else{
            // No target — center aim
                animator.SetFloat("AimX", 0f);
                animator.SetFloat("AimY", 0f);
            }
        }
    }

    private void DrawGun()
    {
        isDrawn = true;
        SetGunVisible(true);

        if (animator != null){
            animator.SetLayerWeight(1, 1f);
            animator.SetTrigger("DrawGun");
        }

        // Lock movement while aiming
        if (movement != null)
            movement.SetMovementLock(true);
    }

    private void HolsterGun(){
        isDrawn = false;
        SetGunVisible(false);

        if (animator != null){
            animator.SetLayerWeight(1, 0f);
            animator.ResetTrigger("DrawGun");
            animator.ResetTrigger("Shoot");
            animator.SetTrigger("Holster");
        }

        // Unlock movement when done aiming
        if (movement != null)
            movement.SetMovementLock(false);
    }

    private void SetGunVisible(bool visible){
        if(!visible){
            gunObject.SetActive(false);
        }
        else{
            gunObject.SetActive(true);
        }
    }

    private void Shoot(){
        nextTimeToShoot = Time.time + shotDelay;
        if (bulletPrefab != null && gunBarrel != null){
            GameObject spawnedBullet = Instantiate(bulletPrefab, gunBarrel.position, gunBarrel.rotation);
            Collider bulletCol = spawnedBullet.GetComponent<Collider>();
            Collider playerCol = GetComponent<Collider>();
            if (bulletCol != null && playerCol != null)
                Physics.IgnoreCollision(bulletCol, playerCol);
                }

        if (animator != null)
            animator.SetTrigger("Shoot");

        if (shootAudio != null)
            shootAudio.Play();

        if (muzzleFlash != null)
            muzzleFlash.Play();
    }
}