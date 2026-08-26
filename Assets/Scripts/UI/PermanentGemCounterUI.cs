using UnityEngine;
using TMPro;

public class PermanentGemCounter : MonoBehaviour
{
    private TMP_Text permanentGemText;

    private void Awake()
    {
        permanentGemText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        if (CurrencyManager.Instance == null)
            return;

        int permanentGems = CurrencyManager.Instance.Gems;

        permanentGemText.text = permanentGems.ToString("000");
    }
}
