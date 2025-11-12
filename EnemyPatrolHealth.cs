using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolHealth : MonoBehaviour
{
    public float maxHealth = 100f; // Maximum health for the enemy
    private float currentHealth; // Current health for the enemy
    public GameObject deathEffect; // Optional: Particle effect or animation on death
    private Animator animator;
    private EnemyPatrolChaseAttack enemyAI;
    private NavMeshAgent navMeshAgent;

    void Start()
    {
        enemyAI = GetComponent<EnemyPatrolChaseAttack>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        currentHealth = maxHealth; // Initialize the enemy's health
        animator = GetComponent<Animator>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(10f);
        }

    }

    // Function for the enemy to take damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage; // Reduce health by the damage amount
        Debug.Log(gameObject.name + " took " + damage + " damage. Health now: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die(); // Call the Die function if health reaches 0
        }
    }

    // Function to handle the enemy's death
    void Die()
    {
        enemyAI.enabled = false;
        navMeshAgent.enabled = false;
        Debug.Log(gameObject.name + " died!");
        animator.SetBool("isWalking", false);
        animator.SetBool("isAttacking", false);
        animator.SetBool("isDead", true);

        // Optional: Play a death effect (like an explosion or particle system)
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        // Optional: Drop loot, give player experience points, etc.
        // For now, we just destroy the enemy object.
        Destroy(gameObject, 3.5f);
    }
}
