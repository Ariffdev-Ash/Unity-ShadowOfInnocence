using UnityEngine.SceneManagement;
using UnityEngine;

public class GOSound : MonoBehaviour
{
    private static GOSound instance;

    public AudioClip mainMenuMusic; // Assign the Main Menu music clip
    public AudioClip gameOverMusic; // Assign the GameOver music clip
    public AudioClip mainGameMusic; // Assign the main game music clip

    private AudioSource audioSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep the music manager across scenes
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Change music based on the scene
        if (scene.name == "MainMenu")
        {
            audioSource.clip = mainMenuMusic;
            audioSource.Play();
        }
        else if (scene.name == "GameOver")
        {
            audioSource.clip = gameOverMusic;
            audioSource.Play();
        }
        else
        {
            audioSource.clip = mainGameMusic;
            audioSource.Play();
        }
    }
}

