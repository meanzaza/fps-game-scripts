using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public Transform target;  // The target the agent will move towards (usually the player).
    public float damageAmount = 10f; // How much damage the enemy deals.
    public float attackCooldown = 1.0f; // Time between attacks.
    public float attackRange = 2f; // Range at which the enemy can attack.
    private float lastAttackTime; // Track time since the last attack.

    private NavMeshAgent agent; // NavMeshAgent component for pathfinding.
    private Animator animator; // Animator component for handling animations.
    private bool isAttacking = false; // Track whether the enemy is currently attacking.

    void Start()
    {
        // Get the NavMeshAgent component attached to the object.
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (target != null && !isAttacking)
        {
            // Move towards the target.
            agent.SetDestination(target.position);

            // Check distance between the enemy and the player for attack.
            float distanceToPlayer = Vector3.Distance(transform.position, target.position);

            if (distanceToPlayer <= attackRange)
            {
                // If within attack range, stop movement and attack.
                agent.isStopped = true;
                animator.SetBool("isWalking", false); // Stop walking animation.
                animator.SetBool("isAttacking", true); // Play attack animation.
                Attack(target.gameObject); // Call attack function.
            }
            else
            {
                // If out of range, resume movement and play walking animation.
                agent.isStopped = false;
                animator.SetBool("isWalking", true); // Play walking animation.
            }
        }
    }

    // Attack function
    void Attack(GameObject player)
    {
        // Check if enough time has passed since the last attack
        if (Time.time > lastAttackTime + attackCooldown)
        {
            agent.enabled= false;
            isAttacking = true; // Set attacking to true to prevent movement.
            animator.SetBool("isAttacking", true); // Trigger the attack animation.

            // Access the PlayerHealth script and deal damage
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount);
                lastAttackTime = Time.time; // Update the last attack time.
            }

            // Stop attacking after a short delay (to allow the animation to complete)
            StartCoroutine(EndAttack());
        }
    }

    // Coroutine to end the attack after a short delay.
    IEnumerator EndAttack()
    {
        yield return new WaitForSeconds(attackCooldown); // Wait for the attack cooldown.
        agent.enabled = true;
        isAttacking = false; // Resume movement.
        agent.isStopped = false; // Allow movement again.
        animator.SetBool("isAttacking", false);
        animator.SetBool("isWalking", true); // Resume walking animation.
    }

    // Detect when the player enters the attack range (trigger collider).
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isAttacking = true; // Set attacking to true.
            agent.isStopped = true; // Stop movement.
            animator.SetBool("isAttacking", true); // Play attack animation.
            animator.SetBool("isWalking", false); // Stop walking animation.
        }
    }

    // Detect when the player exits the attack range (trigger collider).
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isAttacking = false; // End attack mode.
            agent.isStopped = false; // Resume movement.
            animator.SetBool("isWalking", true); // Play walking animation.
            animator.SetBool("isAttacking", false);
        }
    }
}
