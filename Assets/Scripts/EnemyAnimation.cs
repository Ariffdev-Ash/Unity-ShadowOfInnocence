using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    public Transform player; // Reference to the player's transform
    public float attackRange = 10.0f; // Distance at which the enemy attacks

    private Animator animator; // Reference to the Animator component
    private bool isAttacking = false;
    private bool isRunning = false;

    void Start()
    {
        // Get the Animator component attached to the enemy
        animator = GetComponent<Animator>();

        // Check if player is assigned
        if (player == null)
        {
            Debug.LogError("Player transform is not assigned.");
        }
    }

    void Update()
    {
        if (player == null) return;

        // Calculate the distance to the player
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            // If within attack range, stop running and start attacking
            if (!isAttacking)
            {
                isAttacking = true;
                isRunning = false;
                UpdateAnimator();
            }
        }
        else
        {
            // If outside attack range, stop attacking and start running
            if (!isRunning)
            {
                isAttacking = false;
                isRunning = true;
                UpdateAnimator();
            }
        }
    }

    void UpdateAnimator()
    {
        // Update animator parameters
        animator.SetBool("IsRunning", isRunning);
        animator.SetBool("IsAttacking", isAttacking);
    }
}