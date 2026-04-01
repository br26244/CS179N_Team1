using UnityEngine;
using UnityEngine.InputSystem;

public class movementBeta : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;

    private Vector3 movementDir;
    private CharacterController controller;
    private Vector3 lockedCamForward;
    private Vector3 lockedCamRight;

    void Start(){
        controller = GetComponent<CharacterController>();
        UpdateCameraVectors();
    }

    void Update(){
        handleMovement();
    }

    private void UpdateCameraVectors(){
        lockedCamForward = Camera.main.transform.forward;
        lockedCamRight = Camera.main.transform.right;
        lockedCamForward.y = 0f;
        lockedCamRight.y = 0f;
        lockedCamForward.Normalize();
        lockedCamRight.Normalize();
    }
    
    private void handleMovement(){
        float horizontal = 0f;
        float vertical = 0f;
        
        if (Keyboard.current.dKey.isPressed) horizontal += 1f;
        if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.wKey.isPressed) vertical += 1f;
        if (Keyboard.current.sKey.isPressed) vertical -= 1f;

        /*
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
        */

        if((horizontal != 0f || vertical != 0f) && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D))){
            UpdateCameraVectors();
        }

        movementDir = (lockedCamForward * vertical + lockedCamRight * horizontal).normalized;
        if (movementDir.sqrMagnitude > 0.01f){
            controller.Move(movementDir * speed * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(movementDir);
            }
            controller.Move(Vector3.down * 9.81f * Time.deltaTime);
    }
    
}
