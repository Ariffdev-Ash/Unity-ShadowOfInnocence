using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerEnemyCollision : MonoBehaviour
{
    public string gameOverSceneName = "GameOver"; // Name of the Game Over scene
    public Transform enemy; // Reference to the enemy Transform
    public float detectionRadius = 1.0f; // Distance at which the player is considered to collide with the enemy

    void Update()
    {
        // Check the distance between the player and the enemy
        if (enemy != null && Vector3.Distance(transform.position, enemy.position) <= detectionRadius)
        {
            // Load the Game Over scene
            SceneManager.LoadScene(gameOverSceneName);
            Debug.Log("SYAZ NIGGA");
        }
    }
}
