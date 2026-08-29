using UnityEngine;

public class ParkourDectector : MonoBehaviour
{
    [Header("Ground & Wall Detection ")]
    [SerializeField] private float groundDistance = 1.2f;
    [SerializeField] private LayerMask groundLayer;
    //[SerializeField] private float wallRunDistance = 1.2f;

    [Header("Vault Detection")]
    [SerializeField] private float vaultDistance = 1.5f;
    [SerializeField] private LayerMask vaultObstacleLayer;

    [Header("Wall Climb Detection")]
    [SerializeField] private float wallClimbDistance = 1.5f;
    //[SerializeField] private LayerMask wallClimbLayer;

    [Header("Sliding Detection")]
    [SerializeField] private float slideObstacleDistance = 1.5f;
    [SerializeField] private LayerMask slideObstacleLayer;


    private PlayerAnimator playerAnimator;

    public bool IsGrounded 
    { 
        get; 
        private set; 
    }

    

    void Start()
    {
       playerAnimator = GetComponent<PlayerAnimator>();
    }

    void Update()
    {
        DetectGround();
        VaultObstacle();
        //WallClimb();
        WallRun();
    }

    // Checking for the ground using raycasting, we will cast a ray downwards from the player position and check if it hits the ground layer within a certain distance. If it does, we will set IsGrounded to true, otherwise false.
    public void DetectGround()
    {
        // if the player is vaulting, we will not check for the ground detection as the player is in the air and we don't want to set IsGrounded to false while vaulting
        if (playerAnimator.isVaulting)
        {
            return;
        }
            
        Vector3 origin = transform.position ;
        Ray ray = new Ray(origin, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, groundDistance, groundLayer))
        {
            Debug.DrawRay(ray.origin, ray.direction * groundDistance, Color.green);
            //Debug.Log("Is Grounded");
            IsGrounded = true;
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * groundDistance, Color.red);
            //Debug.Log("Is Grounded false");

            IsGrounded = false;
        }
    }




    //Vault Mechanic Description:
    // This method will be called from the PlayerAnimator script to check if the player can vault over an obstacle. It will return true if the player is in front of an obstacle and the raycast hits the vault obstacle layer, otherwise it will return false.
    public bool CanVault()
    {
        return VaultObstacle();
    }

    // Mechanic for vaulting over obstacles. This method will be called when the player is in front of an obstacle and when the raycasts forward and it hit the vault obstacle than the animation will play. The actual implementation of the vaulting logic will depend on the specific requirements of your game, such as the height and distance of the vault, and how you want to animate it.
    public bool VaultObstacle()
    {
        // Implement vaulting logic here

        Ray rayForward = new Ray(transform.position+new Vector3(0,0.5f,0), transform.forward);

        if (Physics.Raycast(rayForward, out RaycastHit hit, vaultDistance, vaultObstacleLayer))
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * vaultDistance, Color.blue);
           
            return true;    // Vault obstacle dectected, return true to trigger vault animation
        }
        else
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * vaultDistance, Color.yellow);

            return false;   // No vault obstacle detected, return false
        }
    }


    // Wall Climbing Mechanic Description:
    public bool CanClimb()
    {
        return WallClimb();
    }

    public bool WallClimb()
    {
        // Implement wall climbing logic here
        Ray rayForward = new Ray(transform.position + new Vector3(0, 0.9f, 0), transform.forward);

        if (Physics.Raycast(rayForward, out RaycastHit hit, wallClimbDistance, groundLayer))    // insted of giving the another layer for wall clime, we can use climb with the ground
        {
            Debug.Log("Wall Climbing");
            Debug.DrawRay(rayForward.origin, rayForward.direction * wallClimbDistance, Color.magenta);

            return true;    // Wall climb obstacle detected, return true to trigger wall climb animation
        }
        else
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * wallClimbDistance, Color.cyan);

            return false;   // No wall climb obstacle detected, return false
        }
    }

    // Wall climb is finished -> Wall Edge Climb Mechanic Description:
    public bool CanEdgeClimb()
    {
        return EdgeClimb();
    }

    public bool EdgeClimb()
    {
        // Implement edge climbing logic here
        Ray rayForward = new Ray(transform.position + new Vector3(0, 1.5f, 0), transform.forward);
        if (Physics.Raycast(rayForward, out RaycastHit hit, wallClimbDistance, groundLayer))    // insted of giving the another layer for wall clime, we can use climb with the ground
        {
            Debug.Log("Edge Climbing ");
            Debug.DrawRay(rayForward.origin, rayForward.direction * wallClimbDistance, Color.darkOrange);
            return true;    // Wall climb obstacle detected, return false to trigger wall climb animation
        }
        else
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * wallClimbDistance, Color.black);
            return false;    // No wall climb obstacle detected, return true to trigger wall edge climb animation
        }
    }


    // Wall Run Mechanic Description:
    public bool CanWallRun()
    {
        return WallRun();
    }

    public bool WallRun()
    {
        //// The ray will be cast from the player's position to the right side of the player, and if it hits a wall within a certain distance, it will return true to trigger the wall run animation. If it doesn't hit a wall, it will return false to stop the wall run animation.
        //Ray rayRight = new Ray(transform.position + new Vector3(0, 1.5f, 0), transform.right);
        //Ray rayLeft = new Ray(transform.position + new Vector3(0, 1.5f, 0), -transform.right);

        //if (Physics.Raycast(rayRight, out RaycastHit hit, wallRunDistance, groundLayer) || Physics.Raycast(rayLeft, out hit, wallRunDistance, groundLayer))    // insted of giving the another layer for wall clime, we can use climb with the ground
        //{

        //    Debug.DrawRay(rayRight.origin, rayRight.direction * wallRunDistance, Color.purple);
        //    Debug.DrawRay(rayLeft.origin, rayLeft.direction * wallRunDistance, Color.purple);
        //    return true;    // Wall run obstacle detected, return false to trigger wall run animation
        //}
        //else
        //{
        //    Debug.DrawRay(rayRight.origin, rayRight.direction * wallRunDistance, Color.orange);
        //    Debug.DrawRay(rayLeft.origin, rayLeft.direction * wallRunDistance, Color.orange);
        //    return false;    // No wall run obstacle detected, return true to trigger wall run animation
        //}
        return false;
    }



    // Slide Mechanic Description:
    public bool CanSlide()
    {
        return Slide();
    }

    public bool Slide()
    {
        //  We will cast a ray from the chest in the forward direction and check if it hits an obstacle within a certain distance. If it does, we will trigger the slide animation and set the player's collider to a smaller size to allow them to slide under the obstacle.
        Ray rayForward = new Ray(transform.position + new Vector3(0, 1.2f, 0), transform.forward);

        if (Physics.Raycast(rayForward, out RaycastHit hit, slideObstacleDistance, slideObstacleLayer))
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * slideObstacleDistance, Color.crimson);
            return true;    // Slide obstacle detected, return true to trigger slide animation
        }
        else
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * slideObstacleDistance, Color.olive);
            return false;   // No slide obstacle detected, return false
        }

       
    }
    private void OnDrawGizmos()
    {
        Ray rayForward = new Ray(transform.position + new Vector3(0, 1.5f, 0), transform.forward*wallClimbDistance);
        Gizmos.color = Color.black;
        Gizmos.DrawRay(rayForward);
    }
}