
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsController : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Slider musicSlider;
    public Slider sfxSlider;

    
public void SetMusicVolume(float volume)
{
    audioMixer.SetFloat("MyExposedParam", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
}

public void SetSFXVolume(float volume)
{
    audioMixer.SetFloat("MyExposedParam 1", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
}

}
