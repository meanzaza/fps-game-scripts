using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BossHealth : MonoBehaviour
{
    public float maxHealth = 100f; // Maximum health for the enemy
    private float currentHealth; // Current health for the enemy
    public GameObject deathEffect; // Optional: Particle effect or animation on death
    private Animator animator;
    private BossAI bossAI;
    private AudioSource footstep;
    public float deathAnimationDuration = 2f; // The approximate length of the death animation
    public GameObject finalkey;

    void Start()
    {
        bossAI = GetComponent<BossAI>();
        currentHealth = maxHealth; // Initialize the enemy's health
        animator = GetComponent<Animator>();
        footstep = GetComponent<AudioSource>();
        footstep.Play();
    }
    void Awake()
    {
        finalkey.SetActive(false);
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
        // Check if the boss is already dead
        if (currentHealth <= 0)
        {
            return; // If health is already zero or below, do nothing
        }

        currentHealth -= damage; // Reduce health by the damage amount
        Debug.Log(gameObject.name + " took " + damage + " damage. Health now: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0; // Ensure health doesn't go below zero
            Die(); // Call the Die function if health reaches 0
        }
    }

    // Function to handle the enemy's death
    void Die()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Dead"))
        {
            return; // Prevent retriggering if already in the dead state
        }

        footstep.Stop();
        bossAI.enabled = false;
        Debug.Log(gameObject.name + " died!");

        // Set the parameters to disable other animations and play the dead animation
        animator.SetBool("isWalking", false);
        animator.SetBool("isShooting", false);
        animator.SetBool("isDead", true); // This should trigger the dead animation state

        // Optional: Play a death effect (like an explosion or particle system)
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, transform.rotation);
        }

        finalkey.SetActive(true);

        // Start the coroutine to delay deactivation
        StartCoroutine(HandleDeath());
    }


    IEnumerator HandleDeath()
    {
        // Wait for the death animation to finish before disabling the game object
        yield return new WaitForSeconds(deathAnimationDuration);
        gameObject.SetActive(false); // Disable the boss object after the animation completes
    }
}
