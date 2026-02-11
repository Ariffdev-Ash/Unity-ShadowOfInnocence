using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsMenu; // Reference to the settings menu GameObject
    public GameObject mainMenu;    // Reference to the main menu GameObject

    // Method to start a new game
    public void NewGame()
    {
        SceneManager.LoadScene(1); // Load the scene with index 1 (New Game)
    }

    // Method to load the tutorial
    public void LoadTutorial()
    {
        SceneManager.LoadScene(6); // Load the scene with index 6 (Tutorial)
    }

    // Method to open the settings menu
    public void OpenSettings()
    {
        mainMenu.SetActive(false);   // Hide the main menu
        settingsMenu.SetActive(true); // Show the settings menu
    }

    // Method to close the application
    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        Application.Quit(); // Exits the application (will only work in a build, not in the editor)
    }
}
