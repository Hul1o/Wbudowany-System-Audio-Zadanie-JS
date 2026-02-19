using UnityEngine;
using UnityEngine.UI;

public class AmbientPanControl : MonoBehaviour
{
    public AudioSource ambientMusic;
    public AudioSource leadSynth;    // Przeci¹gnij tutaj swój obiekt LeadSynthObject
    public AudioSource sliderSound;

    [Range(0f, 1f)]
    public float noisePanStrength = 0.3f;

    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.onValueChanged.AddListener(delegate { OnSliderMove(); });
        }
    }

    void OnSliderMove()
    {
        if (slider == null) return;

        // 1. Panorama G³ównej Muzyki
        if (ambientMusic != null)
        {
            ambientMusic.panStereo = slider.value;
        }

        // 2. Panorama Solówki (Te¿ pe³ny zakres)
        if (leadSynth != null)
        {
            leadSynth.panStereo = slider.value;
        }

        // 3. Panorama Szumu (lekka)
        if (sliderSound != null)
        {
            sliderSound.panStereo = slider.value * noisePanStrength;
            if (!sliderSound.isPlaying) sliderSound.Play();
        }
    }

    public void StopSliderSound()
    {
        if (sliderSound != null) sliderSound.Stop();
    }
}