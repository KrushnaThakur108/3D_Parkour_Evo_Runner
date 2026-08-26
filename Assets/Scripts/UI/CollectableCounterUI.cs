using UnityEngine;
using TMPro;

public class CollectableCounterUI : MonoBehaviour
{
    private TMP_Text collectibleText;

    private void Awake()
    {
        collectibleText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (LevelCurrencyManager.Instance == null)
            return;

        int currentGems = LevelCurrencyManager.Instance.CurrentLevelGems;

        collectibleText.text = currentGems.ToString("000");
    }
}
