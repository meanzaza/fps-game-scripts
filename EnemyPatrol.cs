using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolChaseAttack : MonoBehaviour
{
    public Transform[] waypoints; // Patrol waypoints
    public Transform player; // Reference to the player
    public float chaseDistance = 10f; // Distance to start chasing the player
    public float fieldOfViewAngle = 120f; // Field of view angle for player detection
    public float viewDistance = 15f; // Maximum view distance for detection
    public float patrolSpeed = 3.5f; // Speed while patrolling
    public float chaseSpeed = 6f; // Speed while chasing
    public float attackRange = 2f; // Attack range
    public float damageAmount = 10f; // How much damage the enemy deals
    public float attackCooldown = 1.0f; // Time between attacks
    private float lastAttackTime; // Last attack time
    private NavMeshAgent agent; // NavMeshAgent component
    private int currentWaypointIndex; // Track current waypoint
    private bool isChasing = false; // Whether the enemy is chasing the player
    private bool isAttacking = false; // Whether the enemy is attacking the player
    private Animator animator; // Reference to the Animator
    private PlayerHealth playerHealth; // Reference to the player's health

    void Start()
    {
        agent = GetComponent<NavMeshAgent>(); // Get NavMeshAgent component
        animator = GetComponent<Animator>(); // Get Animator component
        agent.speed = patrolSpeed; // Set initial patrol speed
        currentWaypointIndex = 0; // Start at first waypoint
        GoToNextWaypoint(); // Start patrolling
    }

    void Update()
    {
        // If attacking, skip patrol/chase logic
        if (isAttacking)
            return;

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
            DetectPlayer();
        }
    }

    // Patrol between waypoints
    void Patrol()
    {
        animator.SetBool("isWalking", true); // Play walking animation
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNextWaypoint();
        }
    }

    // Move to the next waypoint
    void GoToNextWaypoint()
    {
        if (waypoints.Length == 0) return;

        agent.destination = waypoints[currentWaypointIndex].position;
        currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length; // Loop waypoints
    }

    // Detect if player is in the field of view
    void DetectPlayer()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
        float distanceToPlayer = directionToPlayer.magnitude;

        if (angleToPlayer < fieldOfViewAngle / 2 && distanceToPlayer < viewDistance)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, directionToPlayer.normalized, out hit, viewDistance))
            {
                if (hit.collider.CompareTag("Player"))
                {
                    isChasing = true;
                    agent.speed = chaseSpeed; // Increase speed when chasing
                    animator.SetBool("isWalking", true); // Set animation to chase
                }
            }
        }
    }

    // Chase the player
    void ChasePlayer()
    {
        agent.SetDestination(player.position); // Chase the player
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Attack if within attack range
        if (distanceToPlayer <= attackRange)
        {
            isAttacking = true;
            animator.SetBool("isWalking", false); // Stop walking animation
            agent.isStopped = true; // Stop moving
            animator.SetBool("isAttacking", true); // Play attack animation
            AttackPlayer();
        }
        else if (distanceToPlayer > chaseDistance)
        {
            isChasing = false; // Stop chasing if the player is too far
            agent.speed = patrolSpeed;
            GoToNextWaypoint(); // Resume patrolling
        }
    }

    // Attack logic
    void AttackPlayer()
    {
        if (Time.time > lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            playerHealth = player.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damageAmount); // Deal damage to the player
            }
        }

        // Start EndAttack coroutine after attack ends
        StartCoroutine(EndAttack());
    }

    // Coroutine to end the attack
    System.Collections.IEnumerator EndAttack()
    {
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
        agent.isStopped = false; // Resume movement after attack
        animator.SetBool("isAttacking", false); // Stop attack animation
        animator.SetBool("isWalking", true); // Resume walking animation if chasing/patrolling
    }

    // Detect when the player enters the attack range (trigger collider)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isAttacking = true;
            agent.isStopped = true; // Stop movement
            animator.SetBool("isWalking", false); // Stop walking animation
            animator.SetBool("isAttacking", true); // Play attack animation
        }
    }

    // Detect when the player exits the attack range (trigger collider)
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isAttacking = false;
            agent.isStopped = false; // Resume movement
            animator.SetBool("isAttacking", false); // Stop attack animation
            animator.SetBool("isWalking", true); // Resume walking animation
        }
    }
}
