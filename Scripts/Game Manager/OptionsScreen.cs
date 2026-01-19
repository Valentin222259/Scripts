using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class OptionsScreen : MonoBehaviour
{
    public static OptionsScreen Instance;
    public Toggle fullscreenToggle,vsyncToggle;

    public List<RessItem> resolutions = new List<RessItem>();

    private int selectedResolution;

    public TMP_Text resolutionLabel;

    public AudioMixer mixer;

    public TMP_Text masterLabel, musicLabel, sfxLabel;

    public Slider masterSlider,musicSlider,sfxSlider;

    private void Start()
    {

        // Load settings
        fullscreenToggle.isOn = Screen.fullScreen;

        if (QualitySettings.vSyncCount == 0)
        { 
            vsyncToggle.isOn = false;
        }
        else
        {
            vsyncToggle.isOn = true;
        }

        bool foundRes = false;
        for (int i = 0;  i < resolutions.Count;  i++)
        {
            if (Screen.width == resolutions[i].horizontal && Screen.height == resolutions[i].vertical)
            { 
                foundRes = true;
                selectedResolution = i;

                UpdateResLabel();
            }
        }

        if (!foundRes)
        {
            RessItem newRes = new RessItem();
            newRes.horizontal = Screen.width;
            newRes.vertical = Screen.height;
            resolutions.Add(newRes);
            selectedResolution = resolutions.Count - 1;
            UpdateResLabel();
        }

        //Load PlayerPrefs
        float masterVolume = PlayerPrefs.GetFloat("masterVolume", 1f);
        float musicVolume = PlayerPrefs.GetFloat("musicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("sfxVolume", 1f);

        //Set slider values
        masterSlider.value = masterVolume;
        musicSlider.value = musicVolume;
        sfxSlider.value = sfxVolume;
        
        //Update labels
        masterLabel.text = Mathf.RoundToInt(masterSlider.value * 100).ToString();
        musicLabel.text = Mathf.RoundToInt(musicSlider.value * 100).ToString();
        sfxLabel.text = Mathf.RoundToInt(sfxSlider.value * 100).ToString();
    }

    public void ResLeft()
    {
        selectedResolution--;
        if (selectedResolution < 0)
        {
            selectedResolution = resolutions.Count - 1;
        }
        UpdateResLabel();
    }
    public void ResRight()
    { 
        selectedResolution++;
        if (selectedResolution >= resolutions.Count)
        {
            selectedResolution =0;
        }
        UpdateResLabel();
    }

    public void UpdateResLabel()
    {
        resolutionLabel.text = resolutions[selectedResolution].horizontal.ToString() + " x " + resolutions[selectedResolution].vertical.ToString();
    }

    public void ApplyGraphics()
    { 
        if (vsyncToggle.isOn)
        {
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            QualitySettings.vSyncCount = 0;
        }

        Screen.SetResolution(resolutions[selectedResolution].horizontal, resolutions[selectedResolution].vertical, fullscreenToggle.isOn);
    }

    public void SetMasterVolume()
    {
        masterLabel.text = Mathf.RoundToInt(masterSlider.value *100).ToString();

        mixer.SetFloat("masterVolume", Mathf.Log10(masterSlider.value) * 20);

        PlayerPrefs.SetFloat("masterVolume", masterSlider.value);
    }
    public void SetMusicVolume()
    {
        musicLabel.text = Mathf.RoundToInt(musicSlider.value * 100).ToString();

        mixer.SetFloat("musicVolume", Mathf.Log10(musicSlider.value) * 20);

        PlayerPrefs.SetFloat("musicVolume", musicSlider.value);

    }
    public void SetSFXVolume()
    {
        sfxLabel.text = Mathf.RoundToInt(sfxSlider.value * 100).ToString();

        mixer.SetFloat("sfxVolume",Mathf.Log10(sfxSlider.value) * 20);

        PlayerPrefs.SetFloat("sfxVolume", sfxSlider.value);
    }
   
}



[System.Serializable]
public class RessItem
{ 
    public int horizontal;
    public int vertical;
}
