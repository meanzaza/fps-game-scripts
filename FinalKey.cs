using UnityEngine;
using UnityEngine.UI; // Needed for UI Text


public class FinalKey : MonoBehaviour
{
    public Text interactText;
    private bool playerInRange = false; // Check if player is in range

    void Awake()
    {
        if (interactText != null)
        {
            interactText.gameObject.SetActive(false); // Ensure the text is hidden at the start
            SetTextAlpha(1f); // Reset the alpha in case it was modified elsewhere
        }
    }

    // When player enters the trigger zone
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (interactText != null)
            {
                interactText.gameObject.SetActive(true); // Show the text when entering the zone
                SetTextAlpha(1f); // Ensure the text is fully visible
            }
            playerInRange = true; // Player is now in range
        }
    }

    // When player leaves the trigger zone
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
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
        // If player is in range and presses 'E' to use the item
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Get reference to player's inventory script and update key status
            PlayerInventory playerInventory = GameObject.FindWithTag("Player").GetComponent<PlayerInventory>();
            if (playerInventory != null)
            {
                playerInventory.haveFinalKey = true; // Set haveKey to true
                interactText.gameObject.SetActive(false);
                Destroy(gameObject); // Destroy the key object
                Debug.Log("Key collected");
            }
        }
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
