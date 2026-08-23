using UnityEngine;

public class RewardedAdManager : MonoBehaviour
{
    public static RewardedAdManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void ShowReviveAd()
    {
        Debug.Log("Show Revive Rewarded Ad...");

        // We are doing the temprory test 
        // Simulate a successfully completed rewarded ad.
        GiveReviveRewarded();
    }

    private void GiveReviveRewarded()
    {
        Debug.Log("Rewarded Ad Completed - Revive Reward Granted");

        GameOverManager gameOverManager = FindFirstObjectByType<GameOverManager>();

        if (gameOverManager != null)
        {
            gameOverManager.RevivePlayer();
        }
        else
        {
            Debug.Log("GameOverManager not found!");
        }
    }




}
