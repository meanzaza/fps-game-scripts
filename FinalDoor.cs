using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinalDoor : MonoBehaviour
{
    public Text interactText;

    public Transform topDoor; // Assign Top Door in the Inspector
    public Transform bottomDoor; // Assign Bottom Door in the Inspector

    public float doorMoveSpeed = 2f; // Speed at which the doors move
    public float doorMoveDistance = 2f; // Distance each door will move up/down

    private bool playerInRange = false;
    private bool isOpening = false; // To prevent reopening

    private Vector3 topDoorInitialPos; // Store initial position of the top door
    private Vector3 bottomDoorInitialPos; // Store initial position of the bottom door
    private Vector3 topDoorTargetPos; // Target position for the top door
    private Vector3 bottomDoorTargetPos; // Target position for the bottom door
    public string sceneName;

    AudioSource doorsound;

    void Start()
    {
        doorsound = GetComponent<AudioSource>();

        // Store initial positions of both doors
        topDoorInitialPos = topDoor.position;
        bottomDoorInitialPos = bottomDoor.position;

        // Calculate target positions (top door moves up, bottom door moves down)
        topDoorTargetPos = topDoorInitialPos + new Vector3(0f, doorMoveDistance, 0f); // Upward (positive Y)
        bottomDoorTargetPos = bottomDoorInitialPos + new Vector3(0f, -doorMoveDistance, 0f); // Downward (negative Y)
    }

    void Awake()
    {
        if (interactText != null)
        {
            interactText.gameObject.SetActive(false); // Ensure the text is hidden at the start
            SetTextAlpha(1f); // Reset the alpha in case it was modified elsewhere
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (interactText != null && !isOpening)
            {
                interactText.gameObject.SetActive(true); // Show the text when entering the zone
                SetTextAlpha(1f); // Ensure the text is fully visible
            }
            playerInRange = true; // Player is now in range
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !isOpening)
        {
            if (interactText != null)
            {
                interactText.gameObject.SetActive(false); // Hide the text when leaving the zone
            }
            playerInRange = false; // Player left the range
        }
    }

    private void Update()
    {
        PlayerInventory playerInventory = GameObject.FindWithTag("Player").GetComponent<PlayerInventory>();

        // If player is in range, presses 'E', and has the key, the doors will move apart
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && playerInventory.haveFinalKey && !isOpening)
        {
            interactText.gameObject.SetActive(false);
            doorsound.Play();
            isOpening = true; // Mark the door as opening
            StartCoroutine(OpenDoors()); // Start the coroutine to open both doors
            playerInventory.haveFinalKey = false;
            Cursor.lockState = CursorLockMode.None; // Unlocks the cursor
            Cursor.visible = true; // Shows the cursor
            SceneManager.LoadScene(sceneName);
        }
    }

    private IEnumerator OpenDoors()
    {
        // Move both doors in opposite vertical directions until they reach their target positions
        while (Vector3.Distance(topDoor.position, topDoorTargetPos) > 0.01f && Vector3.Distance(bottomDoor.position, bottomDoorTargetPos) > 0.01f)
        {
            topDoor.position = Vector3.MoveTowards(topDoor.position, topDoorTargetPos, doorMoveSpeed * Time.deltaTime);
            bottomDoor.position = Vector3.MoveTowards(bottomDoor.position, bottomDoorTargetPos, doorMoveSpeed * Time.deltaTime);
            yield return null; // Wait for the next frame
        }

        // Ensure both doors reach their target positions
        topDoor.position = topDoorTargetPos;
        bottomDoor.position = bottomDoorTargetPos;
    }

    private void SetTextAlpha(float alpha)
    {
        if (interactText != null)
        {
            Color color = interactText.color;
            color.a = alpha;
            interactText.color = color;
        }
    }

}
