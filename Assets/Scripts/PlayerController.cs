using UnityEngine;



public class PlayerController : MonoBehaviour
{
    public CharacterController characterController;

    [SerializeField] public float ForwardSpeed = 5f;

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
        Vector3 move = transform.forward * ForwardSpeed + transform.right * Input.GetAxis("Horizontal") * ForwardSpeed;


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
