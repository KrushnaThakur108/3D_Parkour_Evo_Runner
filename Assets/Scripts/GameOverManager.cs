using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Revive Settings")]
    [SerializeField] private int reviveCost = 10;



    public void ShowGameOver()
    {
        if (gameOverPanel == null)
        {
            Debug.LogWarning("Game over Panel is not assigned!");
            return;
        }

        gameOverPanel.SetActive(true);

        Debug.Log("Game Over UI Shown");
    }

    public void HideGameOver()
    {
        if (gameOverPanel == null)
            return;
            
        gameOverPanel.SetActive(false);

        Debug.Log("Game Over UI is Hidden");
        
    }

    // Temporary revive test
    public void RevivePlayer()
    {
        PlayerController playerController = FindFirstObjectByType<PlayerController>();

        if (playerController == null)
        {
            Debug.LogWarning("PlayerController not found!");
            return;
        }

        // Respawn at the latest checkpoint
        playerController.RespawnAtCheckpoint();

        // Hide Game Over UI
        HideGameOver();

        Debug.Log("Player Revived");
    }

    public void PayForRevivge()
    {
        if (CurrencyManager.Instance  == null)
        {
            Debug.LogWarning("Currency manager not found ! ");
            return;
        }

        bool paymentSuccessful = CurrencyManager.Instance.SpendGems(reviveCost);

        if (!paymentSuccessful)
        {
            Debug.Log("Not enough gems to revive. ");
            return;
        }

        Debug.Log("revive purchased for " + reviveCost + "gemes. ");

        RevivePlayer();

    }

}
