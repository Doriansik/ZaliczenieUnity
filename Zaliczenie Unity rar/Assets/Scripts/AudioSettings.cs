using UnityEngine;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    private void SetMusicVolume(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.MusicSource.volume = value;
            PlayerPrefs.SetFloat("MusicVolume", value);
        }
    }

    private void SetSFXVolume(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SFXSource.volume = value;
            PlayerPrefs.SetFloat("SFXVolume", value);
        }
    }
}
