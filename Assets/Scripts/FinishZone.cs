using UnityEngine;

public class FinishZone : MonoBehaviour
{
    private bool levelFinished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (levelFinished)
            return;

        if (!other.CompareTag("Player"))
            return;

        levelFinished = true;

        Debug.Log("Level Finished");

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
