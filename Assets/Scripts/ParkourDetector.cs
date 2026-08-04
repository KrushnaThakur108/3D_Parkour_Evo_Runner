using UnityEngine;

public class ParkourDectector : MonoBehaviour
{
    [Header("Ground Detection")]
    [SerializeField] private float groundDistance = 1.2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float vaultDistance = 1.5f;
    [SerializeField] private LayerMask vaultObstacleLayer;
    [SerializeField] private float wallClimbDistance = 1.5f;
    //[SerializeField] private LayerMask wallClimbLayer;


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
        WallClimb();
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

            IsGrounded = true;
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * groundDistance, Color.red);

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
            Debug.DrawRay(rayForward.origin, rayForward.direction * wallClimbDistance, Color.magenta);

            return true;    // Wall climb obstacle detected, return true to trigger wall climb animation
        }
        else
        {
            Debug.DrawRay(rayForward.origin, rayForward.direction * wallClimbDistance, Color.cyan);

            return false;   // No wall climb obstacle detected, return false
        }
    }
}