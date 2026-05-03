using UnityEngine;
using UnityEngine.InputSystem;

public class playerDodge : MonoBehaviour
{
    //self explanatory 
    [SerializeField] 
    private float dodgeDist = 2f;
    [SerializeField]
    private float dodgeDurration = 0.2f;
    [SerializeField]
    private float dodgeCooldown = 0.5f;
    [SerializeField]
    private float postDodgeLock = .5f;

    private float movementLockTimer = 0f;

    //for dodge animation
    private Animator animator;

    //refference to char controller
    private CharacterController controller;
    private movementBeta movement;
    private magic magicSystem;
    private GhostTrail ghostTrail;

   

    //self explanatory
    private bool isDodging = false;
    private bool isInvicible = false;
    private float dodgeTimer = 0f;
    private float cooldownTimer = 0f; 

    private Vector3 dodgeDir; //dirrection of the dodge


    //gets info from controller comp, and movement script
    void Start()
    {
        controller = GetComponent<CharacterController>();
        movement = GetComponent<movementBeta>();
        animator = GetComponent<Animator>();
        magicSystem = GetComponent<magic>();
        ghostTrail = GetComponent<GhostTrail>();

    }

    //calls funcs for input, dodging, and cooldown
    void Update() //being called continously
    {
        if (movementLockTimer > 0f)
        {
            movementLockTimer -= Time.deltaTime;

            if (movementLockTimer <= 0f)
            {
                movement.SetMovementLock(false);
            }
        }

        //if the cooldown timer is above 0, count down
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
        
        if(isDodging){
            HandleDodge();
            return;
        }

        if(DodgeInput() && cooldownTimer <= 0f && !IsAiming()){
            StartDodge();
        }


    }

    private bool IsAiming(){
        bool weaponAiming = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        bool spellAiming  = magicSystem != null && magicSystem.IsAiming;
        return weaponAiming || spellAiming;
    }

    //checks for button or key input and returns which one was used
    private bool DodgeInput(){
        bool keyboard = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool gamepad = Gamepad.current != null && Gamepad.current.bButton.wasPressedThisFrame;
        return keyboard || gamepad;
    }

    //moves player to dodge dirrec, based on where the currenet dirrection is
    //i.e if the player is moving forward, they will dodge forward
    //if the player is not moving, they will dodge forward based on where they are facing
    private void StartDodge(){

        dodgeDir = transform.forward;
        isDodging = true;
        isInvicible = true;
        dodgeTimer = dodgeDurration;
        cooldownTimer = dodgeCooldown;
        movement.SetMovementLock(true);
        animator.SetBool("isDodging", true);
        if (ghostTrail != null) ghostTrail.SetGenerate(true);

    }

//actual dodging math
    private void HandleDodge(){
        dodgeTimer -= Time.deltaTime; //sets timer for dodge duration
        float dodgeSpeed = dodgeDist / dodgeDurration; //calculates speed needed to cover dodge distance in dodge duration
        controller.Move(dodgeDir * dodgeSpeed * Time.deltaTime); //moves player in dodge dir at calculated speed
        controller.Move(Vector3.down * 9.81f * Time.deltaTime); //applies gravity during dodge

        if(dodgeTimer <= 0f){ //once timer reaches 0 stop going in curr direction or end dodge
            isDodging = false;
            isInvicible = false;
            movementLockTimer = postDodgeLock;
            animator.SetBool("isDodging", false);
            if (ghostTrail != null) ghostTrail.SetGenerate(false);
            
        }
        
    }

    public bool IsInvicible() => isInvicible; //inheritence
    public bool IsDodging() => isDodging;   //inheritence
}
