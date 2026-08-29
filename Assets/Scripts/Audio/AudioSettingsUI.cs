using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Music")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle musicToggle;

    [Header("SFX")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle sfxToggle;

    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";
    private const string MUSIC_ENABLED_KEY = "MusicEnabled";
    private const string SFX_ENABLED_KEY = "SFXEnabled";

    private const float MIN_DB = -80f;


    private void Start()
    {
        // Load saved settings
        float musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);

        bool musicEnabled = PlayerPrefs.GetInt(MUSIC_ENABLED_KEY, 1) == 1;
        bool sfxEnabled = PlayerPrefs.GetInt(SFX_ENABLED_KEY, 1) == 1;

        // Set UI without triggering events
        musicSlider.SetValueWithoutNotify(musicVolume);
        sfxSlider.SetValueWithoutNotify(sfxVolume);

        musicToggle.SetIsOnWithoutNotify(musicEnabled);
        sfxToggle.SetIsOnWithoutNotify(sfxEnabled);

        // Apply loaded settings
        ApplyMusicVolume();
        ApplySFXVolume();

        // Listen for slider changes
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);

        // Listen for toggle changes
        musicToggle.onValueChanged.AddListener(SetMusicEnabled);
        sfxToggle.onValueChanged.AddListener(SetSFXEnabled);
    }


    // Music
    public void SetMusicVolume(float value)
    {
        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, value);
        PlayerPrefs.Save();

        ApplyMusicVolume();
    }

    private void ApplyMusicVolume()
    {
        float volume = musicSlider.value;

        if (!musicToggle.isOn)
        {
            audioMixer.SetFloat("MusicVolume", MIN_DB);
            return;
        }

        float db = volume <= 0.0001f
            ? MIN_DB
            : Mathf.Log10(volume) * 20f;

        audioMixer.SetFloat("MusicVolume", db);
    }

    public void SetMusicEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(MUSIC_ENABLED_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();

        ApplyMusicVolume();
    }


    // SFX
    public void SetSFXVolume(float value)
    {
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, value);
        PlayerPrefs.Save();

        ApplySFXVolume();
    }

    private void ApplySFXVolume()
    {
        float volume = sfxSlider.value;

        if (!sfxToggle.isOn)
        {
            audioMixer.SetFloat("SFXVolume", MIN_DB);
            return;
        }

        float db = volume <= 0.0001f
            ? MIN_DB
            : Mathf.Log10(volume) * 20f;

        audioMixer.SetFloat("SFXVolume", db);
    }

    public void SetSFXEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(SFX_ENABLED_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();

        ApplySFXVolume();
    }


}
