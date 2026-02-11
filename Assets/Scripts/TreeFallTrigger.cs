using UnityEngine;

public class TreeFallTrigger : MonoBehaviour
{
    public Rigidbody treeRigidbody; // The tree's Rigidbody
    public float fallDelay = 0.5f;  // Delay before the tree falls
    private bool hasFallen = false; // Ensure the tree falls only once

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasFallen) // Check if it's the player
        {
            hasFallen = true; // Mark as fallen to prevent re-triggering
            Invoke("TriggerFall", fallDelay); // Delay the fall for dramatic effect
        }
    }

    void TriggerFall()
    {
        treeRigidbody.isKinematic = false; // Allow the tree to fall
        Debug.Log("Tree is falling!");
    }
}

