using UnityEngine;
using UnityEngine.InputSystem;

public class movementBeta : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    private Vector3 movementDir = Vector3.zero;
    private CharacterController controller;
    private Animator animator;

    // Current camera basis (updated every frame, used to capture direction on key-down)
    private Vector3 camForward;
    private Vector3 camRight;

    // Per-key locked world-space directions, captured at the moment each key is pressed.
    // Held across camera switches until the key is released.
    private Vector3 wLockedDir, aLockedDir, sLockedDir, dLockedDir;
    private bool wWasPressed, aWasPressed, sWasPressed, dWasPressed;

    private bool movementLocked = false;

    public Vector3 MovementDir => movementDir;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        RefreshCameraBasis();
        HandleMovement();
    }

    public void SetMovementLock(bool locked)
    {
        movementLocked = locked;
    }

    private void RefreshCameraBasis()
    {
        if (Camera.main == null) return;

        camForward = Camera.main.transform.forward;
        camRight   = Camera.main.transform.right;
        camForward.y = 0f;
        camRight.y   = 0f;
        camForward.Normalize();
        camRight.Normalize();
    }

    private void HandleMovement()
    {
        bool wDown = !movementLocked && Keyboard.current != null && Keyboard.current.wKey.isPressed;
        bool aDown = !movementLocked && Keyboard.current != null && Keyboard.current.aKey.isPressed;
        bool sDown = !movementLocked && Keyboard.current != null && Keyboard.current.sKey.isPressed;
        bool dDown = !movementLocked && Keyboard.current != null && Keyboard.current.dKey.isPressed;

        // On each key's first frame of press, snapshot the current camera direction.
        // This direction stays frozen until the key is released, so camera switches mid-hold
        // don't redirect the player (FF10 / fixed-camera RPG feel).
        if (wDown && !wWasPressed) wLockedDir =  camForward;
        if (aDown && !aWasPressed) aLockedDir = -camRight;
        if (sDown && !sWasPressed) sLockedDir = -camForward;
        if (dDown && !dWasPressed) dLockedDir =  camRight;

        // Clear locked direction when the key is released so the next press re-captures.
        if (!wDown) wLockedDir = Vector3.zero;
        if (!aDown) aLockedDir = Vector3.zero;
        if (!sDown) sLockedDir = Vector3.zero;
        if (!dDown) dLockedDir = Vector3.zero;

        wWasPressed = wDown;
        aWasPressed = aDown;
        sWasPressed = sDown;
        dWasPressed = dDown;

        // Sum active key contributions using their locked directions.
        Vector3 moveInput = Vector3.zero;
        if (wDown) moveInput += wLockedDir;
        if (aDown) moveInput += aLockedDir;
        if (sDown) moveInput += sLockedDir;
        if (dDown) moveInput += dLockedDir;

        movementDir = moveInput.normalized;

        if (animator != null)
            animator.SetFloat("Speed", movementDir.magnitude);

        if (movementDir.sqrMagnitude > 0.01f)
        {
            controller.Move(movementDir * speed * Time.deltaTime);

            Quaternion targetRotation = Quaternion.LookRotation(movementDir);
            targetRotation = Quaternion.Euler(0f, targetRotation.eulerAngles.y, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        controller.Move(Vector3.down * 9.81f * Time.deltaTime);
    }
}
