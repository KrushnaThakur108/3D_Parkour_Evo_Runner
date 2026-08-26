using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Header("Level Start")]
    [SerializeField] private Transform levelStartPoint;

    private Transform currentCheckpoint;


    public Transform CurrentCheckpoint
    {
        get
        {
            return currentCheckpoint;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint == null)
        {
            Debug.LogWarning("Checkpoint respawn point is null!");
            return;
        }

        currentCheckpoint = checkpoint;

        Debug.Log("Checkpoint reached: " + checkpoint.name);
    }

    public Transform GetRespawnPoint()
    {
        if (currentCheckpoint != null)
        {
            return currentCheckpoint;
        }

        return levelStartPoint;
    }

    private void Update()
    {
        // Temporary test only
        if (Input.GetKeyDown(KeyCode.R))
        {
            GameOverManager gameOverManager = FindFirstObjectByType<GameOverManager>();

            if (gameOverManager != null)
            {
                gameOverManager.RevivePlayer();
            }
            else
            {
                Debug.LogWarning("GameOverManager not found!");
            }
        }
    }



    //Old Code

    //[Header("Level Start")]
    //[SerializeField] private Transform levelStartPoint;

    //private Transform currentCheckpoint;


    //public Transform CurrentCheckpoint
    //{
    //    get
    //    {
    //        return currentCheckpoint;
    //    }
    //}

    //public void SetCheckpoint(Transform checkpoint)
    //{
    //    currentCheckpoint = checkpoint;

    //    Debug.Log("Checkpoint reached: " + checkpoint.name);
    //}

    //public Transform GetRespawnPoint()
    //{
    //    if(currentCheckpoint != null)
    //    {
    //        return currentCheckpoint;
    //    }

    //    return levelStartPoint;
    //}

    //private void Update()
    //{
    //    // Temporary test only 
    //    if (Input.GetKeyDown(KeyCode.R))
    //    {
    //        GameOverManager gameOverManager = FindFirstObjectByType<GameOverManager>();

    //        if (gameOverManager != null)
    //        {
    //            gameOverManager.RevivePlayer();
    //        }
    //        else
    //        {
    //            Debug.LogWarning("PlayerController not found!");
    //        }
    //    }
    //}
}