using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public AudioMixer audioMixer;
    public AudioSource sliderNoiseSource;

    [Header("G³ówna Muzyka")]
    public Slider musicVolumeSlider;

    [Header("Solówka Lead")]
    public Slider leadVolumeSlider; // Przeci¹gnij tutaj SliderLeadSynth

    private bool isMuted = false;

    void Start()
    {
        // Konfiguracja G³ównej Muzyki
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
            SetMusicVolume(musicVolumeSlider.value);
        }

        // Konfiguracja Solówki
        if (leadVolumeSlider != null)
        {
            leadVolumeSlider.onValueChanged.AddListener(SetLeadVolume);
            SetLeadVolume(leadVolumeSlider.value);
        }
    }

    // Funkcja dla G³ównej Muzyki
    public void SetMusicVolume(float value)
    {
        if (!isMuted)
        {
            float dB = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20;
            audioMixer.SetFloat("MusicVolume", dB);
        }
    }

    // Funkcja dla Solówki
    public void SetLeadVolume(float value)
    {
        if (!isMuted)
        {
            float dB = Mathf.Log10(Mathf.Max(0.0001f, value)) * 20;
            audioMixer.SetFloat("LeadVolume", dB);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;

            if (isMuted)
            {
                audioMixer.SetFloat("MusicVolume", -80f);
                audioMixer.SetFloat("LeadVolume", -80f);
                if (sliderNoiseSource != null) sliderNoiseSource.mute = true;
            }
            else
            {
                SetMusicVolume(musicVolumeSlider.value);
                SetLeadVolume(leadVolumeSlider.value);
                if (sliderNoiseSource != null) sliderNoiseSource.mute = false;
            }
        }
    }
}