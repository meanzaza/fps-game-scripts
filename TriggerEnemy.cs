using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerEnemy : MonoBehaviour
{
    public GameObject[] enemies;  // Array of enemies whose AI scripts will be activated

    void Awake()
    {
        foreach (GameObject enemy in enemies)
        {
            enemy.GetComponent<EnemyAI>().enabled = false;  // Enable the enemy AI script
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            // Activate (enable) the AI script for each enemy
            foreach (GameObject enemy in enemies)
            {
                enemy.GetComponent<EnemyAI>().enabled = true;  // Enable the enemy AI script
            }

            // Optionally, you can destroy the GameObject if it's no longer needed
            Destroy(gameObject);
        }

        // Check if the player entered the trigger
        if (other.CompareTag("Player"))
        {
            // Activate (enable) the AI script for each enemy
            foreach (GameObject enemy in enemies)
            {
                enemy.GetComponent<EnemyAI>().enabled = true;  // Enable the enemy AI script
            }

            // Optionally, you can destroy the GameObject if it's no longer needed
            Destroy(gameObject);
        }
    }
}