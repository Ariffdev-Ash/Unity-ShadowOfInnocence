using UnityEngine;

public class MainMenuInitializer : MonoBehaviour
{
    void Start()
    {
        // Unlock the mouse after the scene has fully loaded
        UnlockMouse();
    }

    private void UnlockMouse()
    {
        // Unlock the mouse cursor and make it visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("Mouse Unlocked and Visible");
    }
}