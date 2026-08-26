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

    public void ShowDoubleRewardAd()
    {
        Debug.Log("Showing 2X Rewarded Ad...");

        // TEMPORARY TEST
        // Simulate a successfully completed rewarded ad.
        GiveDoubleReward();
    }

    private void GiveDoubleReward()
    {
        Debug.Log("2X Rewarded Ad Completed - Double Reward Granted");

        GameWinManager gameWinManager = FindFirstObjectByType<GameWinManager>();

        if (gameWinManager != null)
        {
            gameWinManager.ClaimDoubleReward();
        }
        else
        {
            Debug.LogWarning("GameWinManager not found!");
        }
    }


}
