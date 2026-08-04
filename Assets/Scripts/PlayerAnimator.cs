using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private ParkourDectector parkourDectector;

    private bool wasGrounded;
    public bool isVaulting;

    PlayerController playerController;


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

        WallClimbAnimation();
    }

    // This method checks if the player was grounded in the previous frame and is not grounded in the current frame. If this condition is true, it means the player has jumped, and we trigger the "Jump" animation.
    void JumpAnimation()
    {
        //if(wasGrounded && !parkourDectector.IsGrounded)
        {
            animator.SetBool("isGrounded", wasGrounded);

        }
        if(!wasGrounded)
            Debug.Log("JumpAnimation called");
    }


    // Vault animation will be triggered when the player is in front of an obstacle and the raycast hits the vault obstacle layer. We will set a trigger parameter in the animator to play the vault animation.
    void VaultAnimation()
    {
        if (parkourDectector.CanVault()&&!isVaulting)
        {
            playerController.ForwardSpeed = 5.0f;
            Debug.Log("VaultAnimation called");
            animator.applyRootMotion = true;
            isVaulting = true;

            animator.SetTrigger("Vault");
            Invoke("stopRootMotion", 0.5f);

        }
    }

    void stopRootMotion()
    {   

        animator.applyRootMotion = false;
        playerController.ForwardSpeed = 15.0f;
        isVaulting = false;
    }

    //private void OnAnimatorMove()
    //{
    //    if (!isVaulting) return;

    //    Vector3 delta = animator.deltaPosition;
    //    delta.x = 0f;   // Ignore sideways movement
    //    transform.position += delta;
    //    transform.rotation *= animator.deltaRotation;
    //}

    void WallClimbAnimation()
    {
        if(parkourDectector.CanClimb())
        {
            Debug.Log("WallClimbAnimation called");
            animator.SetTrigger("WallClimb");
        }
    }
}
