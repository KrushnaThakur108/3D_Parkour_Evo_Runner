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
    private float jumpHeight = 2f;
    public bool isJumping = false;
    public bool isSliding = false;

    public bool isDead = false;
    public bool isLevelCompleted = false;
    private ParkourDectector parkourDectector;
    public GameObject TutorialUI;

    private bool isTutorial;
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        parkourDectector = GetComponent<ParkourDectector>();

        if(PlayerPrefs.GetInt("CurrentLevel", 0)==0)
        {
            Debug.LogError("" + PlayerPrefs.GetInt("CurrentLevel",0));
            isTutorial = true;
        }    
    }


    void Update()
    {

        if (isDead || isLevelCompleted) // Nothing  inside player controller will work after death
            return;


        // Handle horizontal input for mobile or mouse
        HandleHorizontalInput();


        if (!GameplayStartUI.Instance.gameplayStarted)
            return;



        Vector3 move = transform.forward * ForwardSpeed + transform.right * horizontalInput * ForwardSpeed;


        // For Gravity should apply in our game, we need to apply it to the vertical velocity
        if (parkourDectector.IsGrounded && verticalVelocity < 0)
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
                if (isTutorial)
                {
                    if (TutorialUI != null)
                    {
                        TutorialUI.SetActive(false);
                        isTutorial = false;
                    }

                }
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
        if (parkourDectector.IsGrounded)
        {
            isJumping = false;

            verticalVelocity = 0f;
        }
        // If the player is not grounded and is not jumping, we will apply the jump force to the vertical velocity and set isJumping to true
        else if (parkourDectector.IsGrounded == false && !isJumping && !isSliding)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2.0f * gravity);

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


    // Fuctiuon to tell the dead state of the player
    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Stops all the movement of player
        verticalVelocity = 0f;
        isJumping = false;
        isSliding = false;

        // Disable CharacterController so the player completely stops
        characterController.enabled = false;

        // Freeze Animator
        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.speed = 0f;
        }

        Debug.Log("Player death stste activated");
    }




    // This functionb will help to respawn the player at the latest checkpoint
    public void RespawnAtCheckpoint()
    {
        CheckpointManager checkpointManager = FindAnyObjectByType<CheckpointManager>();

        if (checkpointManager == null)
        {
            Debug.LogWarning("CheckpointManager not found!");
            return;
        }

        Transform respawnPoint = checkpointManager.GetRespawnPoint();

        if (respawnPoint == null)
        {
            Debug.LogWarning("No respawn point available!");
            return;
        }

        // Stop the CharacterController before teleporting
        characterController.enabled = false;

        // Reset movement state
        verticalVelocity = 0f;
        isJumping = false;
        isSliding = false;

        // Reset death state
        isDead = false;

        // Teleport
        transform.position = respawnPoint.position;

        // Make sure physics knows about the new position
        Physics.SyncTransforms();

        // Enable CharacterController again
        characterController.enabled = true;

        // Resume animator
        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.speed = 1f;
        }

        Debug.Log("Player respawned at: " + respawnPoint.name);


        //Old Code
        //CheckpointManager checkpointManager = FindFirstObjectByType<CheckpointManager>();

        //if (checkpointManager == null)
        //{
        //    Debug.LogWarning("CheckpointManager not found!");
        //    return;
        //}

        //Transform respawnPoint = checkpointManager.GetRespawnPoint();

        //if (respawnPoint == null)
        //{
        //    Debug.LogWarning("No respawn point available!");
        //    return;
        //}

        //// Disable CharacterController before teleporting
        //characterController.enabled = false;

        //// Move the player to the checkpoint
        //transform.position = respawnPoint.position;

        ////Reset Vertical velocity movement
        //verticalVelocity = 0f;

        //// Reset player states 
        //isJumping = false;
        //isSliding = false;
        //isDead = false;

        //// Enable CharacterController again
        //characterController.enabled = true;

        ////Resume Animator
        //Animator animator = GetComponent<Animator>();

        //if (animator != null)
        //{
        //    animator.speed = 1f;
        //}

        //Debug.Log("Player respawned at: " + respawnPoint.name);
    }



    public void CompleteLevel()
    {
        if (isLevelCompleted)
            return;

        isLevelCompleted = true;

        verticalVelocity = 0f;
        isJumping = false;
        isSliding = false;

        // Disable CharacterController
        characterController.enabled = false;

        // Freeze Animator
        Animator animator = GetComponent<Animator>();

        if(animator != null)
        {
            animator.speed = 0f;
        }

        Debug.Log("Player level complete state achived");
    }
}

