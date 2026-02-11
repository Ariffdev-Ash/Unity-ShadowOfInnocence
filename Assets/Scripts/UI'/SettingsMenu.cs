using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    public AudioMixer mainMixer;
    public GameObject settingsMenu; // Reference to the settings menu Canvas/GameObject
    public GameObject mainMenu;    // Reference to the main menu Canvas/GameObject

    public void SetVolume(float volume)
    {
        mainMixer.SetFloat("volume", volume);
    }

    public void SetFullscreen(bool IsFullscreen)
    {
        Screen.fullScreen = IsFullscreen;
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void GoToMainMenu()
    {
        settingsMenu.SetActive(false); // Hide the settings menu
        mainMenu.SetActive(true);      // Show the main menu
    }
}
