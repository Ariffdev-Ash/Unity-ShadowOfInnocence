using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScrollingLoreWithSkip : MonoBehaviour
{
    public TextMeshProUGUI loreText;       // Reference to the TMP component
    public float scrollSpeed = 20f;       // Speed of scrolling
    public float endPositionY = 1000f;    // End position for scrolling
    public string nextSceneName = "GameScene"; // Name of the next scene
    public GameObject skipButton;         // Reference to the Skip button

    private RectTransform textTransform;

    void Start()
    {
        textTransform = loreText.GetComponent<RectTransform>();

        // Ensure the skip button is active at the start
        if (skipButton != null)
        {
            skipButton.SetActive(true);
        }
    }

    void Update()
    {
        // Scroll the text upwards
        textTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

        // Transition to the next scene when the text finishes scrolling
        if (textTransform.anchoredPosition.y >= endPositionY)
        {
            LoadNextScene();
        }
    }

    public void SkipLore()
    {
        skipButton.SetActive(false);
        StartCoroutine(FadeOutAndLoadNextScene());
    }


    private IEnumerator FadeOutAndLoadNextScene()
    {
        CanvasGroup canvasGroup = loreText.GetComponentInParent<CanvasGroup>();
        if (canvasGroup != null)
        {
            while (canvasGroup.alpha > 0)
            {
                canvasGroup.alpha -= Time.deltaTime;
                yield return null;
            }
        }

        LoadNextScene();
    }


    void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}

