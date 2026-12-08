using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer musicMixer;
    [SerializeField] private AudioMixer sfxMixer;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        float volume = 0;
        
        //MUSIC
        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            volume = PlayerPrefs.GetFloat("MusicVolume");
            SetMusicVolume(volume);
            UpdateMusicSliderValues(volume);
        }
        else
        {
            // HALF OF MAX VALUE
            SetMusicVolume(-40);
            UpdateSFXSliderValues(-40);
        }
        
        //SFX
        if (PlayerPrefs.HasKey("SFXVolume"))
        {
            volume = PlayerPrefs.GetFloat("SFXVolume");

            SetSFXVolume(volume);
            UpdateSFXSliderValues(volume);
        }
        else
        {
            // HALF OF MAX VALUE
            SetMusicVolume(-40);
            UpdateSFXSliderValues(-40);
        }
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        musicMixer.SetFloat("volume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        sfxMixer.SetFloat("volume", volume);
    }



    private void UpdateMusicSliderValues(float volume)
    {
        musicSlider.value = volume;
    }

    private void UpdateSFXSliderValues(float volume)
    {
        sfxSlider.value = volume;
    }
}
