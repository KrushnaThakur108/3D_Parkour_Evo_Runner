using UnityEngine;

public class GemPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Gem Collected");

        if(LevelCurrencyManager.Instance != null)
        {
            LevelCurrencyManager.Instance.AddLevelGem(1);
        }
        else
        {
            Debug.LogWarning("LevelCurrencyManager not found!");
        }

        Destroy(gameObject);
    }
}
