using UnityEngine;

public class FinishZone : MonoBehaviour
{
    [SerializeField] private GameObject confettiFX;

    private bool levelFinished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (levelFinished)
            return;

        if (!other.CompareTag("Player"))
            return;

        levelFinished = true;

        Debug.Log("Level Finished");

        //Play winning sound
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWinningSounds();
        }
        else
        {
            Debug.LogWarning("AudioManager not Found!");
        }

        // Play Confetti FX
        if (confettiFX != null)
        {
            confettiFX.transform.position = transform.position;
            confettiFX.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Confetti FX not assigned!");
        }


        PlayerController playerController = other.GetComponent<PlayerController>();

        if (playerController != null)
        {
            playerController.CompleteLevel();
        }

        GameWinManager gameWinManager = FindFirstObjectByType<GameWinManager>();

        if (gameWinManager != null )
        {
            gameWinManager.ShowGameWin();
        }
        else
        {
            Debug.LogWarning("GameWinManager not Found!");
        }
    }
}
