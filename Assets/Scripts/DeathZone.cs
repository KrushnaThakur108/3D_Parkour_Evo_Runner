using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Player Died");

        PlayerController playerController = other.GetComponent<PlayerController>();

        if (playerController != null )
        {
            playerController.Die();
        }

        GameOverManager gameOverManager = FindFirstObjectByType<GameOverManager>();

        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
        else
        {
            Debug.LogWarning("GameOverManager not found!");
        }
    }
}
