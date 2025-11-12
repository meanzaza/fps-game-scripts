using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBulletBehavior : MonoBehaviour
{
    public GameObject hitvfxPrefab; // Visual effect prefab for bullet impact
    public Transform vfxSpawnPoint; // The position where the visual effect will spawn

    void OnCollisionEnter(Collision collision)
    {
        // Instantiate the hit visual effect
        GameObject hitvfx = Instantiate(hitvfxPrefab, vfxSpawnPoint.position, vfxSpawnPoint.rotation);

        // Check if the bullet hits the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Get the PlayerHealth component from the player and apply damage
            PlayerHealth playerhealth = collision.gameObject.GetComponent<PlayerHealth>();

            if (playerhealth != null)
            {
                playerhealth.TakeDamage(20f); // Apply damage to the player
            }
        }

        // Destroy the visual effect after 1 second
        Destroy(hitvfx, 1f);

        // Destroy the bullet
        Destroy(gameObject);
    }
}

