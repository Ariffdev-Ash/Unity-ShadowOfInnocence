using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Required for scene management

public class PaperCollector : MonoBehaviour
{
    public int totalPapers = 5; // Total number of papers needed to win
    private int collectedPapers = 0; // Number of papers collected

    public Text papersCollectedText; // UI text to display collected papers
    public GameObject winMessage; // UI element to display when the game is won

    public bool isGameActive = true; // To check if the game is still active

    void Start()
    {
        // Initialize UI elements
        UpdatePapersCollectedText();
        winMessage.SetActive(false);

        // Lock and hide the cursor during gameplay
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (!isGameActive) return; // Stop updates if the game is over
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isGameActive) return; // Prevent interaction if the game is over

        // Check if the player collides with a paper
        if (other.CompareTag("Paper"))
        {
            CollectPaper(other.gameObject);
        }
    }

    void CollectPaper(GameObject paper)
    {
        collectedPapers++;
        Destroy(paper); // Remove the paper from the scene
        UpdatePapersCollectedText();

        if (collectedPapers >= totalPapers)
        {
            WinGame();
        }
    }

    void UpdatePapersCollectedText()
    {
        // Update the UI text to show collected papers
        papersCollectedText.text = "Papers Collected: " + collectedPapers + "/" + totalPapers;
    }

    void WinGame()
    {
        isGameActive = false; // Stop the game
        winMessage.SetActive(true); // Display the win message
        Debug.Log("You win! All papers collected.");

        // Delay before loading the Main Menu
        StartCoroutine(LoadMainMenuAfterDelay(3f)); // Wait for 3 seconds
    }

    System.Collections.IEnumerator LoadMainMenuAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Reset cursor visibility and state before switching scenes
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        SceneManager.LoadScene("MainMenu"); // Replace "MainMenu" with your actual scene name
    }
}
