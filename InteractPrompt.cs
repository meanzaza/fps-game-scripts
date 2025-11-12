using UnityEngine;
using UnityEngine.UI;

public class InteractPrompt : MonoBehaviour
{
    public Text interactText; // Reference to the UI Text
    public float fadeDuration = 1f; // Duration for fading in/out

    private bool isPlayerInRange = false;
    private float targetAlpha = 0f; // Target alpha value (0 = transparent, 1 = visible)
    private bool isFading = false;

    void Start()
    {
        SetTextAlpha(0f); // Ensure the text starts invisible
    }

    void Update()
    {
        // If player presses 'E' key in range
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            // Add interaction logic here
            Debug.Log("Player interacted with the object");
            isFading = true;
        }

        // If fading is triggered, smoothly adjust the alpha value
        if (isFading)
        {
            float currentAlpha = Mathf.Lerp(GetTextAlpha(), targetAlpha, Time.deltaTime / fadeDuration);
            SetTextAlpha(currentAlpha);

            // Stop fading if alpha is close to the target value
            if (Mathf.Abs(GetTextAlpha() - targetAlpha) < 0.01f)
            {
                SetTextAlpha(targetAlpha);
                isFading = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            targetAlpha = 1f; // Fade in
            isFading = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            targetAlpha = 0f; // Fade out
            isFading = true;
        }
    }

    // Helper method to get the current alpha of the text
    private float GetTextAlpha()
    {
        return interactText.color.a;
    }

    // Helper method to set the alpha of the text
    private void SetTextAlpha(float alpha)
    {
        Color color = interactText.color;
        color.a = alpha;
        interactText.color = color;
    }
}
