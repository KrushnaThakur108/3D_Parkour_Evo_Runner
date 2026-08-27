using UnityEngine;

public class GemPickup : MonoBehaviour
{
    [SerializeField] private GameObject collectFX;
    [SerializeField] private float fxDuration = 1f;

    private bool collected = false;


    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        collected = true;

        // play gem collection sound 
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGemCollection();
        }
        else
        {
            Debug.LogWarning("AudioManager not Found!");
        }


        // Move FX to the gem's position
        if (collectFX != null)
        {
            collectFX.transform.position = transform.position;
            collectFX.SetActive(true);

            // Disable FX after it finishes
            Invoke(nameof(DisableFX), fxDuration);
        }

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

        DisableFX();
    }

    private void DisableFX()
    {
        if (collectFX != null)
        {
            collectFX.SetActive(false);
        }
    }
}
