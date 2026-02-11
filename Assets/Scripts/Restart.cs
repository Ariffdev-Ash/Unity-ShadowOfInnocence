using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControlButtons : MonoBehaviour
{
    private void Start()
    {
        // Unlock the mouse cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void RestartGame()
    {
        // Reload the current scene
        SceneManager.LoadScene(1);

    }

    public void ExitGame()
    {
        // Quit the application
        SceneManager.LoadScene(0);
        Debug.Log("Game is exiting..."); // This log is useful for testing in the editor
    }
}
