using UnityEngine;
using UnityEngine.UI;

public class PopupUITextSetActive : MonoBehaviour
{
    // Reference to the UI Text GameObject
    public GameObject uiTextObject;

    // The text to display when entering the trigger
    [TextArea(3, 10)]
    public string message = "Welcome to the zone!";

    // Time in seconds for how long the UI should stay visible
    public float displayDuration = 0.5f;

    private Text uiText;

    private void Start()
    {
        // Ensure the UI Text GameObject is initially hidden
        if (uiTextObject != null)
        {
            uiTextObject.SetActive(false);
            uiText = uiTextObject.GetComponent<Text>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is tagged as "Player"
        if (other.CompareTag("Player"))
        {
            if (uiTextObject != null && uiText != null)
            {
                // Set the text content and activate the GameObject
                uiText.text = message;
                uiTextObject.SetActive(true);
                // Start coroutine to deactivate the GameObject after the duration
                StartCoroutine(HideTextAfterDelay());
            }
        }
    }

    private System.Collections.IEnumerator HideTextAfterDelay()
    {
        // Wait for the specified duration
        yield return new WaitForSeconds(displayDuration);
        // Deactivate the Text GameObject
        if (uiTextObject != null)
        {
            uiTextObject.SetActive(false);
        }
    }
}
