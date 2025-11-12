using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public GameObject hitvfxPrefab;
    public Transform vfxSpawnPoint;

    void OnCollisionEnter(Collision collision)
    {
        GameObject hitvfx = Instantiate(hitvfxPrefab, vfxSpawnPoint.position, vfxSpawnPoint.rotation);
        // Optionally, add logic for what happens when the bullet hits something.
        // For example, check if the object hit is a specific target or player:
        // if (collision.gameObject.tag == "Enemy") { }

        // Destroy the bullet on collision
        Destroy(hitvfx, 1f);
        Destroy(gameObject);

    }
}