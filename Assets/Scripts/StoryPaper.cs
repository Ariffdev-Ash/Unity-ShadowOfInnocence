using UnityEngine;
using UnityEngine.UI;

public class StoryPaper : MonoBehaviour
{
    public string storyMessage; // Unique story message for this paper
    public Text messageDisplay; // UI Text component to show the story
    public float messageDisplayTime = 5f; // Time the message stays visible

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure only the player triggers the event
        {
            ShowMessage();
            Destroy(gameObject); // Remove the paper from the world
        }
    }

    void ShowMessage()
    {
        messageDisplay.text = storyMessage; // Display the story message
        CancelInvoke("ClearMessage"); // Ensure multiple papers don't overlap clearing
        Invoke("ClearMessage", messageDisplayTime); // Clear message after a delay
    }

    void ClearMessage()
    {
        messageDisplay.text = ""; // Clear the message text
    }
}

