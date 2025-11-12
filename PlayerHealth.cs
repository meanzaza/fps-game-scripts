using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // For UI elements

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f; // Maximum health
    private float currentHealth; // Current health
    public Slider healthBar; // Assign this in the inspector
    public Text healthText; // Text UI to display health, assign in the inspector
    public string sceneName;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Locks the cursor at the center of the screen
        Cursor.visible = false;
        currentHealth = maxHealth; // Initialize health to max value
        healthBar.maxValue = maxHealth; // Set max value for the health bar
        healthBar.value = currentHealth; // Initialize health bar to full

        UpdateHealthText(); // Initialize health text
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10f);
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            Heal(10f);
        }
    }

    // Function to take damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage; // Reduce health
        healthBar.value = currentHealth; // Update the health bar value
        UpdateHealthText(); // Update the health text

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Function to heal
    public void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        healthBar.value = currentHealth; // Update the health bar
        UpdateHealthText(); // Update the health text
    }

    // Update the health text to display the current health
    void UpdateHealthText()
    {
        healthText.text = currentHealth.ToString("0"); // Display health as a whole number
    }

    void Die()
    {
        Destroy(gameObject);
        Debug.Log(gameObject.name + " died!");

        // Unlock and show the cursor
        Cursor.lockState = CursorLockMode.None; // Unlocks the cursor
        Cursor.visible = true; // Shows the cursor

        SceneManager.LoadScene(sceneName);
    }
}
