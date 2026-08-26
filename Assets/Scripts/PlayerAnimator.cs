
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{

    private Animator animator;
    private ParkourDectector parkourDectector;

    private bool wasGrounded;
    public bool isVaulting;
    public bool isClimbing;
    public bool isEdgeClimbing;
    public bool isWallRunning;

    public bool isGameStarted;

    PlayerController playerController;
    public float centerY = 0.45f;   //n storing y position of character controller

    void Start()
    {
        animator = GetComponent<Animator>();
        parkourDectector = GetComponent<ParkourDectector>();
        playerController = GetComponent<PlayerController>();

        wasGrounded = parkourDectector.IsGrounded;
        animator.applyRootMotion = false;

    }


    void Update()
    {
        if (!GameplayStartUI.Instance.gameplayStarted)
        {
            return;
        }

        if(playerController.ForwardSpeed > 0)
        {
            animator.SetBool("StartGame", true);
        }


        JumpAnimation();
        wasGrounded = parkourDectector.IsGrounded;

        // Check if the player is in front of an obstacle and the raycast hits the vault obstacle layer
        VaultAnimation();
        if(isVaulting)
        {
            animator.SetBool("isVaulting", true);
        }
        else
        {
            animator.SetBool("isVaulting", false);
        }

        animator.SetBool("isGrounded", wasGrounded);


        //Climbing the Wall
        WallClimbAnimation();


        // Running over the wall
        //WallRunAnimation(); // We are not having the All Run Animation.

        // Sliding
        SlideAnimation();

    }


    // This method checks if the player was grounded in the previous frame and is not grounded in the current frame. If this condition is true, it means the player has jumped, and we trigger the "Jump" animation.
    void JumpAnimation()
    {
        if (wasGrounded)
        {
            animator.SetBool("isGrounded", wasGrounded);

        }
        //if(!wasGrounded)
        //    Debug.Log("JumpAnimation called");
    }


    // Vault animation will be triggered when the player is in front of an obstacle and the raycast hits the vault obstacle layer. We will set a trigger parameter in the animator to play the vault animation.
    void VaultAnimation()
    {
        if (parkourDectector.CanVault() && !isVaulting && !playerController.isJumping)
        {
            playerController.ForwardSpeed = 5.0f;
            Debug.Log("VaultAnimation called");
            animator.applyRootMotion = true;
            isVaulting = true;

            animator.SetTrigger("Vault");
            Invoke("stopRootMotion", 0.55f);

        }

    }


    void stopRootMotion()
    {   

        animator.applyRootMotion = false;
        playerController.ForwardSpeed = 15.0f;
        isVaulting = false;
        playerController.characterController.height = 0.9f;

    }

    //private void OnAnimatorMove()
    //{
    //    if (!isVaulting) return;

    //    Vector3 delta = animator.deltaPosition;
    //    delta.x = 0f;   // Ignore sideways movement
    //    transform.position += delta;
    //    transform.rotation *= animator.deltaRotation;
    //}


    // Wall animation wiill be triggered when the player is in front of a wall and the raycast hits the wall climbable layer. We will set a bool parameter in the animator to play the wall climb animation.
    void WallClimbAnimation()
    {
        if (parkourDectector.CanClimb())
        {
            playerController.verticalVelocity = 2.0f;
            //Debug.Log("WallClimbAnimation called");
            animator.SetBool("isClimbing", true);
            isClimbing = true;
        }
        else
        {
            if (isClimbing)
            {
                Debug.Log("edgeclimbing called");
                playerController.verticalVelocity = 5.0f;

                animator.applyRootMotion = true;

                animator.SetBool("isClimbing", false);
                isClimbing = false;
                //playerController.characterController.height = 0.5f;
                Invoke("stopRootMotion", 1.5f);
            }

        }


    }


    void EdgeClimbAnimation()   // used for animation climbing the edge of wall at the end of wall climbing. This will be triggered when the player is in front of a wall and the raycast hits the wall climbable layer and the player is at the edge of the wall. We will set a trigger parameter in the animator to play the edge climb animation.
    {
        if (parkourDectector.CanEdgeClimb())
        {
            Debug.Log("EdgeClimbAnimation called");
            animator.SetBool("isEdgeClimbing", true);
        }
    }



    // Wall Run Anumation Description:
    // Wall Run Animation -> Side walls Left and Right 
    void WallRunAnimation()
    {

        if (parkourDectector.CanWallRun() && !isClimbing)
        {
            Debug.Log("Wall Run Animation Called");
            animator.applyRootMotion = true;


            isWallRunning = true;
            animator.SetBool("isWallRunning", isWallRunning);
        }
        else
        {
            isWallRunning = false;
            animator.SetBool("isWallRunning", isWallRunning);
        }

    }



    //Slide Animation Description:
    // Slide Animation -> When the player is in front of an obstacle and the raycast hits the slide obstacle layer. We will set a trigger parameter in the animator to play the slide animation.

    void SlideAnimation()
    {
        if(parkourDectector.CanSlide()&& !playerController.isSliding)
        {
            //Debug.Break();
            Debug.Log("Slide Animation Called");
            //animator.applyRootMotion = true;
            playerController.characterController.height = 0.4f;
            playerController.characterController.center = new Vector3(0, 0.25f, 0);
            animator.SetTrigger("Slide");
            playerController.isSliding = true;
            Invoke("ResetCharacterHeight", 0.5f);

        }
    }
    void ResetCharacterHeight()
    {
        playerController.characterController.height = 0.9f;
        //animator.applyRootMotion = false;
        playerController.isSliding = false;
        playerController.characterController.center = new Vector3(0,centerY, 0);    

    }


}
