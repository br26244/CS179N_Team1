using UnityEngine;
using UnityEngine.InputSystem;
using Cinemachine;

public class LockOn : MonoBehaviour
{
    [SerializeField] 
    private float lockOnRange = 50f; //can be changed

    [SerializeField] 
    private LayerMask enemyLayer; //object must have enemy layer to be locked on

    [SerializeField] 
    private Transform lockOnIndicator; //widget

    [SerializeField] 
    private Camera lockOnCamera; //get cam


    [SerializeField]
    private float cyclePressThreshold = 0.5f; //how long stick needs to be held

    [SerializeField]
    private float cycleReleaseThreshold = 0.3f; //how far stick needs to return before allowing another cycle



    private Transform lockedTarget;
    private bool isLockedOn = false;
    private movementBeta movementScript;
    private CinemachineBrain cinemachineBrain;
    private camSwitch currentZone;

    private int heldCycleDirection = 0; // 0 = neutral, -1 = left, 1 = right
    private float lastCycleTime = -Mathf.Infinity;

    public bool IsLockedOn => isLockedOn;
    public Transform LockedTarget => lockedTarget;

    void Start()
    {
        movementScript = GetComponent<movementBeta>();
        cinemachineBrain = FindObjectOfType<CinemachineBrain>();
    }

    private Camera GetActiveCamera(){
        if (lockOnCamera != null)
            return lockOnCamera;

        if (cinemachineBrain != null && cinemachineBrain.OutputCamera != null)
            return cinemachineBrain.OutputCamera; // Return the active Cinemachine camera if available

        if (Camera.main != null)
            return Camera.main;

        return Camera.current;
    }

    void Update()
    {
        HandleLockOnInput();
        HandleCycleInput();

        if (isLockedOn){
            // Break lock on if target is gone
            if (lockedTarget == null){
                ClearLockOn();
                return;
            }

            // Break lock on if target is out of range
            if (Vector3.Distance(transform.position, lockedTarget.position) > lockOnRange){
                ClearLockOn();
                return;
            }

            // Break lock on if target is not in current zone
            if (currentZone != null && !IsEnemyInCurrentZone(lockedTarget)){
                ClearLockOn();
                return;
            }

            UpdateIndicator();
        }
    }

    private void HandleCycleInput()
{
    if (!isLockedOn) 
    {
        heldCycleDirection = 0;
        return;
    }

    int inputDirection = 0;

    // Keyboard
    if (Keyboard.current != null)
    {
        bool leftHeld = Keyboard.current.leftArrowKey.isPressed;
        bool rightHeld = Keyboard.current.rightArrowKey.isPressed;

        if (rightHeld && !leftHeld)
            inputDirection = 1;
        else if (leftHeld && !rightHeld)
            inputDirection = -1;
    }

    // Gamepad only if keyboard is not already providing direction
    if (inputDirection == 0 && Gamepad.current != null)
    {
        float stickX = Gamepad.current.rightStick.x.ReadValue();

        // If currently neutral, only activate after crossing press threshold
        if (heldCycleDirection == 0)
        {
            if (stickX >= cyclePressThreshold)
                inputDirection = 1;
            else if (stickX <= -cyclePressThreshold)
                inputDirection = -1;
        }
        else
        {
            // Stay "held" until stick comes back near center
            if (Mathf.Abs(stickX) <= cycleReleaseThreshold)
                heldCycleDirection = 0;
        }
    }

    // Keyboard release handling
    if (Keyboard.current != null)
    {
        bool noArrowHeld = !Keyboard.current.leftArrowKey.isPressed && !Keyboard.current.rightArrowKey.isPressed;
        if (noArrowHeld && (Gamepad.current == null || Mathf.Abs(Gamepad.current.rightStick.x.ReadValue()) <= cycleReleaseThreshold))
        {
            heldCycleDirection = 0;
        }
    }

    // Only cycle on transition from neutral -> direction
    if (inputDirection != 0 && heldCycleDirection == 0)
    {
        heldCycleDirection = inputDirection;
        CycleTarget(inputDirection);
    }
}

    private void OnTriggerEnter(Collider other){
        camSwitch zone = other.GetComponent<camSwitch>();
        if (zone != null){
            currentZone = zone;

            // Break lock on if current target is not in new zone
            if (isLockedOn && lockedTarget != null && !IsEnemyInCurrentZone(lockedTarget)){
                ClearLockOn();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        camSwitch zone = other.GetComponent<camSwitch>();
        if (zone != null && currentZone == zone){
            // Break lock on when leaving a zone
            if (isLockedOn)
                ClearLockOn();

            currentZone = null;
        }
    }

    private bool IsEnemyInCurrentZone(Transform enemy){
        if (currentZone == null) return true;

        Collider zoneCollider = currentZone.GetComponent<Collider>();
        if (zoneCollider == null) return true;

        return zoneCollider.bounds.Contains(enemy.position); //returns true if enemy is within the bounds of the current triggerzone
    }

    private void HandleLockOnInput(){
        bool lockOnPressed =
            (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.rightStickButton.wasPressedThisFrame);

        if (lockOnPressed){
            if (isLockedOn)
                ClearLockOn();
            else
                FindTarget();
        }
    }

    private void FindTarget(){
        Collider[] enemies = Physics.OverlapSphere(transform.position, lockOnRange, enemyLayer); //array of collider objects in range with enemy layer
        if (enemies.Length == 0) return;

        Transform bestTarget = null;
        float closestDistance = Mathf.Infinity; //we might have to organize a data structure to store the enemies in the current zone 
        // and their distances to the player then sort it by distance and pick the closest one that is visible on screen

        Camera activeCamera = GetActiveCamera();

        foreach (Collider enemy in enemies){
            // Only lock on to enemies in the current zone
            if (!IsEnemyInCurrentZone(enemy.transform)) continue;

            // Only lock on to enemies visible on screen
            if (activeCamera != null){
                Vector3 screenPos = activeCamera.WorldToViewportPoint(enemy.transform.position); //return enemy position camera
                bool isInView = screenPos.z > 0 && screenPos.x > 0 && screenPos.x < 1 && screenPos.y > 0 && screenPos.y < 1;
                if (!isInView) continue;
            }

            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance){
                closestDistance = distance;
                bestTarget = enemy.transform;
            }
        }

        if (bestTarget != null){
            lockedTarget = bestTarget;
            isLockedOn = true;

            if (lockOnIndicator != null)
                lockOnIndicator.gameObject.SetActive(true);
        }
    }

    

    private void UpdateIndicator(){
        if(lockOnIndicator == null || lockedTarget == null) return;

        Camera activeCamera = GetActiveCamera();
        if (activeCamera == null) return;

        Vector3 enemyToCamera = (activeCamera.transform.position - lockedTarget.position).normalized;
        Vector3 offset = enemyToCamera * 0.5f;
        lockOnIndicator.position = lockedTarget.GetComponent<Collider>().bounds.center + offset;  // Adjust as needed for better visibility

        lockOnIndicator.rotation = Quaternion.LookRotation(
            lockOnIndicator.position - activeCamera.transform.position
        ); // Make the indicator face the camera
    }

    private void ClearLockOn(){
        isLockedOn = false;
        lockedTarget = null;

        if (lockOnIndicator != null)
            lockOnIndicator.gameObject.SetActive(false);
    }

    public void CycleTarget(int direction)
{
    if (lockedTarget == null) return;

    Camera activeCamera = GetActiveCamera();
    if (activeCamera == null) return;

    Collider[] enemies = Physics.OverlapSphere(transform.position, lockOnRange, enemyLayer);
    if (enemies.Length <= 1) return;

    System.Collections.Generic.List<Transform> validTargets = new System.Collections.Generic.List<Transform>();

    foreach (Collider enemy in enemies)
    {
        Transform candidate = enemy.transform;

        if (!IsEnemyInCurrentZone(candidate)) continue;

        Vector3 screenPos = activeCamera.WorldToViewportPoint(candidate.position);
        bool isInView = screenPos.z > 0f &&
                        screenPos.x >= 0f && screenPos.x <= 1f &&
                        screenPos.y >= 0f && screenPos.y <= 1f;

        if (!isInView) continue;

        validTargets.Add(candidate);
    }

    if (validTargets.Count <= 1) return;

    
    validTargets.Sort((a, b) =>
    {
        Vector3 aScreen = activeCamera.WorldToViewportPoint(a.position);
        Vector3 bScreen = activeCamera.WorldToViewportPoint(b.position);

        float xDiff = Mathf.Abs(aScreen.x - bScreen.x);

        // Treat targets with nearly same screen X as belonging to same "column"
        if (xDiff < 0.08f)
        {
            // farther targets first; reverse this if you prefer front row first
            return aScreen.z.CompareTo(bScreen.z);
        }

        return aScreen.x.CompareTo(bScreen.x);
    });

    int currentIndex = validTargets.IndexOf(lockedTarget);
    if (currentIndex == -1) return;

    int nextIndex = currentIndex + direction;

    if (nextIndex < 0)
        nextIndex = validTargets.Count - 1;
    else if (nextIndex >= validTargets.Count)
        nextIndex = 0;

    lockedTarget = validTargets[nextIndex];

    if (lockOnIndicator != null)
        lockOnIndicator.gameObject.SetActive(true);
}
}