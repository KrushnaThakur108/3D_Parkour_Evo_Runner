using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip gemCollectionSound;
    [SerializeField] private AudioClip winningSound;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayGemCollection()
    {
        if (gemCollectionSound != null)
        {
            sfxSource.PlayOneShot(gemCollectionSound);
        }
    }

    public void PlayWinningSounds()
    {
        if(winningSound != null)
        {
            sfxSource.PlayOneShot(winningSound);
        }
    }
}
