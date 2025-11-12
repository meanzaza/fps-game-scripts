using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAI : MonoBehaviour
{
    public GameObject bulletPrefab; // Assign the bullet prefab in the Inspector
    public List<Transform> bulletSpawnPoints; // List of bullet spawn points
    public float shootingInterval = 2f; // Time between shots
    public float bulletForce = 20f; // Force applied to the bullet to make it move
    public float rotationSpeed = 2f; // Speed at which the boss rotates to face the player
    public float torsoHeightOffset = 1.5f; // Offset to aim at player's torso

    public float shootCooldown = 2f;
    public float stuntTime = 1f; // Time between each shot
    public Transform player;
    private Animator animator;
    private bool canShoot = true; // Flag to control shooting

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; // Assuming the player has the "Player" tag
        animator = GetComponent<Animator>(); // Get the boss's Animator
    }

    void Update()
    {
        if (canShoot)
        {
            ShootBullets();
        }
        else
        {
            RotateTowardsPlayer();
        }
    }

    void RotateTowardsPlayer()
    {
        // Ensure walking (rotating) animation is active during rotation
        if (!animator.GetBool("isWalking"))
        {
            animator.SetBool("isWalking", true);
        }
        animator.SetBool("isShooting", false); // Disable shooting animation

        // Adjust the target position to aim at the player's torso (add the height offset)
        Vector3 playerTorsoPosition = player.position + new Vector3(0, torsoHeightOffset, 0);

        // Rotate the boss towards the player's torso
        Vector3 directionToPlayer = (playerTorsoPosition - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(directionToPlayer);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
    }

    void ShootBullets()
    {
        // Stop rotating and play shooting animation
        animator.SetBool("isWalking", false); // Disable walking animation
        animator.SetBool("isShooting", true); // Enable shooting animation

        // Adjust the target position to aim at the player's torso (add the height offset)
        Vector3 playerTorsoPosition = player.position + new Vector3(0, torsoHeightOffset, 0);

        // Iterate through each spawn point to shoot one bullet
        foreach (Transform spawnPoint in bulletSpawnPoints)
        {
            // Calculate the direction towards the player's torso from the current bullet spawn point
            Vector3 directionToPlayer = (playerTorsoPosition - spawnPoint.position).normalized;

            // Instantiate the bullet at the current spawn point
            GameObject bullet = Instantiate(bulletPrefab, spawnPoint.position, Quaternion.identity);

            // Apply force to the bullet's rigidbody to move it towards the player
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            bulletRb.AddForce(directionToPlayer * bulletForce, ForceMode.Impulse);
        }

        // After shooting, disable shooting and start cooldown
        Stunt();
        canShoot = false;
        StartCoroutine(Cooldown()); // Start the cooldown as a coroutine
    }

    IEnumerator Cooldown()
    {
        // Cooldown period after shooting, during which the boss will rotate towards the player
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true; // Ready to shoot again

        // Re-enable walking/rotation animation after cooldown
        animator.SetBool("isWalking", true);
        animator.SetBool("isShooting", false); // Ensure shooting animation is disabled
    }

    IEnumerator Stunt()
    {
        yield return new WaitForSeconds(stuntTime);
    }
}
