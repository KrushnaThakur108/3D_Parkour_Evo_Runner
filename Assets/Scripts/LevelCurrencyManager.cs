using UnityEngine;

public class LevelCurrencyManager : MonoBehaviour
{
    public static LevelCurrencyManager Instance;

    [Header("Current Level Currency")]
    [SerializeField] private int currentLevelGems = 0;

    public int CurrentLevelGems
    {
        get
        {
            return currentLevelGems;
        }
    }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddLevelGem(int amount)
    {
        if (amount <= 0)
            return;

        currentLevelGems += amount;

        Debug.Log("Level Gems: " + currentLevelGems);
    }

    public void ResetLevelGems()
    {
        currentLevelGems = 0;

        Debug.Log("Level Gems Reset");
    }
}
