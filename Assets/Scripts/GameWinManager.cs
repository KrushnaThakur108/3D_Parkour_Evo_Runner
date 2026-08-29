using UnityEngine;

public class GameWinManager : MonoBehaviour
{
    [Header("Game Win UI")]
    [SerializeField] private GameObject gameWinPanel;

    private bool levelComplated = false;
    private bool rewardClaimed = false;

    public void ShowGameWin()
    {
        if (levelComplated)
            return;

        levelComplated = true;

        if (gameWinPanel == null)
        {
            Debug.LogWarning("Game Win Panel is not assigned!");
            return;
        }

        gameWinPanel.SetActive(true);

        Debug.Log("Game Win UI Shown");
    }

    public bool IsLevelCompleted()
    {
        return levelComplated;
    }
    public void LoadNextLevelViaLevelManager()
    {
        LevelManager.Instance.LoadNextLevel();
    }
    public void ClaimReward()
    {
        Debug.Log("ClaimReward called on GameWinManager: " + gameObject.name);

        if (!levelComplated)
        {
            Debug.LogWarning("Level rewared has already been claimed!");
            return;
        }

        if(rewardClaimed)
        {
           Debug.LogWarning("Level reward has already  been claimed");
            return;
        }

        if (LevelCurrencyManager.Instance == null)
        {
            Debug.LogWarning("LevgelCurrencyManager not found!");
            return;
        }

        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("CurrencyManager not found!");
            return;
        }

        int rewardAmount = LevelCurrencyManager.Instance.CurrentLevelGems;

        CurrencyManager.Instance.AddGems(rewardAmount);

        rewardClaimed = true;

        Debug.Log("Level Rewarded Claimed: " + rewardAmount + " Gems");

    }

    public void ClaimDoubleReward()
    {
        if(!levelComplated)
        {
            Debug.LogWarning("Level is not completed yet!");
            return;
        }

        if(rewardClaimed)
        {
            Debug.LogWarning("Level Reward has already been claimed!");
            return;
        }

        if(LevelCurrencyManager.Instance == null)
        {
            Debug.LogWarning("LevelCurrencyManager not found!");
            return;
        }

        if(CurrencyManager.Instance == null)
        {
            Debug.LogWarning("CurrencyManager not found!");
            return;
        }

        int rewardAmount = LevelCurrencyManager.Instance.CurrentLevelGems;

        int doubleReward = rewardAmount * 2;

        CurrencyManager.Instance.AddGems(doubleReward);

        rewardClaimed = true;

        Debug.Log("2X Reward Claimed: " + doubleReward + "Gems");
    }
}
