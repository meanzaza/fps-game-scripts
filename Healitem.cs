using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Needed for UI Text

public class HealItemWithTextFade : MonoBehaviour
{
    public float healAmount = 20f; // Amount of health restored by the item
    public Text interactText; // Reference to the UI Text
    private bool playerInRange = false; // Check if player is in range

    void Awake()
    {
        if (interactText != null)
        {
            interactText.gameObject.SetActive(false); // Ensure the text is hidden at the start
            SetTextAlpha(1f); // Reset the alpha in case it was modified elsewhere
        }
    }

    void Update()
    {
        // If player is in range and presses 'E' to use the item
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Get the PlayerHealth component from the player
            PlayerHealth playerHealth = GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount); // Heal the player
                interactText.gameObject.SetActive(false); // Hide the text after healing
                Destroy(gameObject); // Destroy the healing item after use
                Debug.Log("Healing item used");
            }
        }
    }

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
            Debug.Log("Player entered healing zone");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (interactText != null)
            {
                interactText.gameObject.SetActive(false); // Hide the text when leaving the zone
            }
            playerInRange = false; // Player left the range
            Debug.Log("Player left healing zone");
        }
    }

    // Helper function to set the alpha of the text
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
