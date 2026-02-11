using UnityEngine;

public class ProximityAudio : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public float activationDistance = 10f; // Distance within which audio starts playing

    private AudioSource audioSource; // Reference to the AudioSource
    private bool isPlaying = false; // Track if audio is currently playing

    void Start()
    {
        // Get the AudioSource component attached to this GameObject
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource component missing from Slender!");
        }
    }

    void Update()
    {
        // Calculate the distance between Slender and the player
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= activationDistance)
        {
            if (!isPlaying)
            {
                audioSource.Play();
                isPlaying = true;
            }
        }
        else
        {
            if (isPlaying)
            {
                audioSource.Stop();
                isPlaying = false;
            }
        }
    }
}