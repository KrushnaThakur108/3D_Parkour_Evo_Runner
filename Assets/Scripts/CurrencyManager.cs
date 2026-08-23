using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    [Header("Currency")]
    [SerializeField] private int gems = 50;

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
    }

    public void AddGems(int amount)
    {
        if (amount <= 0)
            return;

        gems += amount;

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

        Debug.Log("Gems Spent: " + amount + " | Remaining Gems " + gems);

        return true;
    }

    public bool HasEnoughGems(int amount)
    {
        return gems >= amount;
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
