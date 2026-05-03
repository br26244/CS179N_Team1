using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform gunHand;     // hand bone the weapon parents to
    [SerializeField] private AudioSource shootAudio;

    private Animator animator;
    private RuntimeAnimatorController baseController;
    private WeaponInventory inventory;
    private LockOn lockOn;
    private movementBeta movement;

    private WeaponData currentWeapon;
    private GameObject spawnedModel;
    private Transform muzzlePoint;
    private ParticleSystem muzzleFlash;

    private bool isDrawn;
    public bool IsDrawn => isDrawn;

    // FaceLockedTarget reads this to aim with the correct muzzle transform.
    public Transform ActiveMuzzle => isDrawn ? muzzlePoint : null;

    private float nextShotTime;
    private Coroutine burstCoroutine;

    // ── Lifecycle ────────────────────────────────────────────────────────────

    void Awake()
    {
        animator        = GetComponent<Animator>();
        baseController  = animator != null ? animator.runtimeAnimatorController : null;
        inventory       = GetComponent<WeaponInventory>();
        lockOn          = GetComponent<LockOn>();
        movement        = GetComponent<movementBeta>();

        // Ensure layer 1 is off before any Start() fires so we don't see the draw animation.
        animator?.SetLayerWeight(1, 0f);

        inventory.OnWeaponEquipped += OnWeaponEquipped;
    }

    void OnDestroy()
    {
        if (inventory != null)
            inventory.OnWeaponEquipped -= OnWeaponEquipped;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        bool shifting = Keyboard.current.leftShiftKey.isPressed;

        if (shifting)
        {
            if (!isDrawn) DrawWeapon();
            HandleFiring();
        }
        else if (isDrawn)
        {
            HolsterWeapon();
        }
    }

    void LateUpdate()
    {
        if (!isDrawn || animator == null || lockOn == null) return;

        if (lockOn.IsLockedOn && lockOn.LockedTarget != null)
        {
            Vector3 dir = lockOn.LockedTarget.position - transform.position;
            float angle = Vector3.SignedAngle(new Vector3(dir.x, 0f, dir.z), dir, transform.right);
            animator.SetFloat("AimX", 0f);
            animator.SetFloat("AimY", Mathf.Clamp(angle / 90f, -1f, 1f));
        }
        else
        {
            animator.SetFloat("AimX", 0f);
            animator.SetFloat("AimY", 0f);
        }
    }

    // ── Weapon equip event ───────────────────────────────────────────────────

    void OnWeaponEquipped(WeaponData weapon)
    {
        currentWeapon = weapon;
        if (!isDrawn) return;

        // Hot-swap the model if gun is already drawn
        DestroyModel();
        SpawnModel();
    }

    // ── Draw / Holster ───────────────────────────────────────────────────────

    void DrawWeapon()
    {
        isDrawn = true;
        SpawnModel();
        animator?.SetLayerWeight(1, 1f);
        animator?.SetTrigger("DrawGun");
        movement?.SetMovementLock(true);
    }

    void HolsterWeapon()
    {
        isDrawn = false;

        if (burstCoroutine != null)
        {
            StopCoroutine(burstCoroutine);
            burstCoroutine = null;
        }

        DestroyModel();
        RestoreAnimatorController();
        animator?.SetLayerWeight(1, 0f);
        animator?.ResetTrigger("DrawGun");
        animator?.ResetTrigger("Shoot");
        animator?.SetTrigger("Holster");
        movement?.SetMovementLock(false);
    }

    // ── Model management ─────────────────────────────────────────────────────

    void SpawnModel()
    {
        if (currentWeapon?.modelPrefab == null || gunHand == null) return;

        spawnedModel = Instantiate(currentWeapon.modelPrefab, gunHand);
        spawnedModel.transform.localPosition = currentWeapon.handPositionOffset;
        spawnedModel.transform.localRotation = Quaternion.Euler(currentWeapon.handRotationOffset);

        Transform found = spawnedModel.transform.Find(currentWeapon.muzzleName);
        muzzlePoint = found != null ? found : spawnedModel.transform;

        // Muzzle flash is optional — attach a ParticleSystem as a child of the muzzle in the prefab.
        muzzleFlash = muzzlePoint.GetComponentInChildren<ParticleSystem>();

        if (currentWeapon.animatorOverride != null && animator != null)
            animator.runtimeAnimatorController = currentWeapon.animatorOverride;
    }

    void DestroyModel()
    {
        if (spawnedModel != null)
        {
            Destroy(spawnedModel);
            spawnedModel = null;
            muzzlePoint  = null;
            muzzleFlash  = null;
        }
    }

    void RestoreAnimatorController()
    {
        if (animator != null && baseController != null)
            animator.runtimeAnimatorController = baseController;
    }

    // ── Firing ───────────────────────────────────────────────────────────────

    void HandleFiring()
    {
        if (currentWeapon == null || muzzlePoint == null) return;

        switch (currentWeapon.fireMode)
        {
            case FireMode.Auto:
                if (Keyboard.current.pKey.isPressed && Time.time >= nextShotTime)
                    FireShot();
                break;

            case FireMode.Burst:
                if (Keyboard.current.pKey.wasPressedThisFrame
                    && Time.time >= nextShotTime
                    && burstCoroutine == null)
                    burstCoroutine = StartCoroutine(BurstFire());
                break;

            case FireMode.Single:
            case FireMode.Spread:
                if (Keyboard.current.pKey.wasPressedThisFrame && Time.time >= nextShotTime)
                    FireShot();
                break;
        }
    }

    void FireShot()
    {
        nextShotTime = Time.time + currentWeapon.shotDelay;
        SpawnProjectiles();
        PlayFireEffects();
    }

    void SpawnProjectiles()
    {
        int count = currentWeapon.fireMode == FireMode.Spread
            ? Mathf.Max(1, currentWeapon.pelletsPerShot)
            : 1;

        // Gather every collider on the player and the held weapon model so
        // pellets firing at spread angles don't immediately clip into them.
        Collider[] ignoreCols = GetIgnoreColliders();
        var spawnedCols = new System.Collections.Generic.List<Collider>();

        for (int i = 0; i < count; i++)
        {
            Quaternion spawnRot = muzzlePoint.rotation;

            if (currentWeapon.spreadAngle > 0f)
            {
                float half = currentWeapon.spreadAngle * 0.5f;
                spawnRot = spawnRot * Quaternion.Euler(
                    Random.Range(-half, half),
                    Random.Range(-half, half),
                    0f);
            }

            GameObject bullet = Instantiate(
                currentWeapon.bulletPrefab, muzzlePoint.position, spawnRot);

            Collider bulletCol = bullet.GetComponent<Collider>();
            if (bulletCol != null)
            {
                foreach (Collider c in ignoreCols)
                    Physics.IgnoreCollision(bulletCol, c);

                // Ignore collisions between pellets fired in the same shot.
                foreach (Collider prev in spawnedCols)
                    Physics.IgnoreCollision(bulletCol, prev);

                spawnedCols.Add(bulletCol);
            }

            Projectile proj = bullet.GetComponent<Projectile>();
            proj?.Init(
                currentWeapon.bulletDamage,
                currentWeapon.bulletSpeed,
                currentWeapon.bulletLifeTime,
                currentWeapon.bloodEffectPrefab,
                currentWeapon.sparkEffectPrefab);
        }
    }

    Collider[] GetIgnoreColliders()
    {
        // All colliders on the player hierarchy + all colliders on the weapon model.
        var cols = new System.Collections.Generic.List<Collider>(
            GetComponentsInChildren<Collider>(true));

        if (spawnedModel != null)
            cols.AddRange(spawnedModel.GetComponentsInChildren<Collider>(true));

        return cols.ToArray();
    }

    void PlayFireEffects()
    {
        animator?.SetTrigger("Shoot");
        muzzleFlash?.Play();

        if (shootAudio != null && currentWeapon.shootSound != null)
        {
            shootAudio.clip = currentWeapon.shootSound;
            shootAudio.Play();
        }
    }

    IEnumerator BurstFire()
    {
        // Block re-entry during the burst
        nextShotTime = float.MaxValue;

        for (int i = 0; i < currentWeapon.burstCount; i++)
        {
            SpawnProjectiles();
            PlayFireEffects();
            yield return new WaitForSeconds(currentWeapon.burstDelay);
        }

        nextShotTime   = Time.time + currentWeapon.shotDelay;
        burstCoroutine = null;
    }
}
