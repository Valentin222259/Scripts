using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioMixer mixer;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        // Load saved volumes and convert to decibels
        if (PlayerPrefs.HasKey("masterVolume"))
        {
            float sliderValue = PlayerPrefs.GetFloat("masterVolume");
            mixer.SetFloat("masterVolume", Mathf.Log10(sliderValue) * 20);
        }
        if (PlayerPrefs.HasKey("musicVolume"))
        {
            float sliderValue = PlayerPrefs.GetFloat("musicVolume");
            mixer.SetFloat("musicVolume", Mathf.Log10(sliderValue) * 20);
        }
        if (PlayerPrefs.HasKey("sfxVolume"))
        {
            float sliderValue = PlayerPrefs.GetFloat("sfxVolume");
            mixer.SetFloat("sfxVolume", Mathf.Log10(sliderValue) * 20);
        }
    }
}