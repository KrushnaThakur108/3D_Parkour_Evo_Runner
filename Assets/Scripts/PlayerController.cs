using UnityEngine;



public class PlayerController : MonoBehaviour
{
    public CharacterController characterController;

    [SerializeField] public float ForwardSpeed = 5f;

    [Header("Player Control Inputs")]
    // Mobile / Mouse Horizontal Controls

    //[SerializeField] private GameplayStartUI gameplayStartUI;

    [SerializeField] private float horizontalSensitivity = -1f;

    private float horizontalInput = 0f;


    private float gravity = -9.81f;
    public float verticalVelocity = 0f;
    private float jumpHeight = 1.5f;
    public bool isJumping = false;
    public bool isSliding = false;


    void Start()
    {
        characterController = GetComponent<CharacterController>();
     
    }


    void Update()
    {
        // Handle horizontal input for mobile or mouse
        HandleHorizontalInput();


        if (!GameplayStartUI.Instance.gameplayStarted)
            return;

        Vector3 move = transform.forward * ForwardSpeed + transform.right * horizontalInput * ForwardSpeed;


        // For Gravity should apply in our game, we need to apply it to the vertical velocity
        if (characterController.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = 0f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;

        // To move the character controller, we need to use the Move method and pass in the movement vector multiplied by deltaTime
        characterController.Move(move * Time.deltaTime);


        JumpMovement();
    }



    // Handle horizontal input for mobile or mouse
    void HandleHorizontalInput()
    {
        // Check for the first gameplay input
        // Mobile first touch
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                GameplayStartUI.Instance.StartGameplay();
            }
        }

        // Mouse first press
        if (Input.GetMouseButtonDown(0))
        {
            GameplayStartUI.Instance.StartGameplay();
        }


        horizontalInput = 0f;

        // Mobile touch input

        if(Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            float screenCentre = Screen.width / 2f;

            //distance of finger from screen centre
            float horizontalPosition = touch.position.x - screenCentre;

            // Convert to -1 to +1
            horizontalInput = horizontalPosition / screenCentre;

            // Sensitivity
            horizontalInput *= -horizontalSensitivity;

            // Keep input in range of -1 to +1
            horizontalInput = Mathf.Clamp(horizontalInput, -1f, 1f);

            return;

        }

        // Mouse input

        Vector2 mousePosition = Input.mousePosition;

        float mouseScreenCentre = Screen.width / 2f;

        //distance of mouse from screen centre
        float mouseHorizontalPosition = mousePosition.x - mouseScreenCentre;

        // Convert to -1 to +1
        horizontalInput = mouseHorizontalPosition / mouseScreenCentre;

        // Sensitivity
        horizontalInput *= horizontalSensitivity;

        // Keep input between -1 and 1
        horizontalInput = Mathf.Clamp(-horizontalInput, -1f, 1f);

    }




    void JumpMovement()
    {
        // it should check for the player is in ground or not if not then apply the force only one time to the player and then it should not apply the force again until the player is grounded again
        if (characterController.isGrounded)
        {
            isJumping = false;

            verticalVelocity = 0f;
        }
        // If the player is not grounded and is not jumping, we will apply the jump force to the vertical velocity and set isJumping to true
        else if (characterController.isGrounded == false && !isJumping && !isSliding)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            isJumping = true;

        }

        else
        {
            //Player is in mid-air and force was already applied. 
            // Apply continuous gravity to pull them back down.
            verticalVelocity += gravity * Time.deltaTime;

        }


        characterController.Move(Vector3.up * verticalVelocity * Time.deltaTime);

    }

}
