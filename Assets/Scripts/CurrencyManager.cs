using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    private const string GemsKey = "PlayerGems";

    [Header("Currency")]
    [SerializeField] private int gems = 0;

    public int Gems
    {
        get
        {
            return gems;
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

        DontDestroyOnLoad(gameObject);

        LoadGems();
    }

    public void AddGems(int amount)
    {
        if (amount <= 0)
            return;

        gems += amount;

        SaveGems();

        Debug.Log("Gems Added: " + amount + " | Total Gems: " + gems);
    }

    public bool SpendGems(int amount)
    {
        if(amount <= 0)
            return false;
        
        if (gems < amount)
        {
            Debug.Log("Not enough gems!");

            return false;
        }

        gems -= amount;

        SaveGems();

        Debug.Log("Gems Spent: " + amount + " | Remaining Gems " + gems);

        return true;
    }

    public bool HasEnoughGems(int amount)
    {
        return gems >= amount;
    }

    private void SaveGems()
    {
        PlayerPrefs.SetInt(GemsKey, gems);
        PlayerPrefs.Save();

        Debug.Log("Gems Saved: " + gems);
    }

    private void LoadGems()
    {
        gems = PlayerPrefs.GetInt(GemsKey, 0);

        Debug.Log("Gems Loaded: " + gems);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            AddGems(10);
        }
        
        if(Input.GetKeyDown(KeyCode.P))
        {
            SpendGems(5);
        }
    }

}
