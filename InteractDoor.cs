using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractDoor : MonoBehaviour
{
    public Text interactText;
    public Transform doorHinge;  // Assign the door's hinge point or rotation center
    public float openAngle = 90f; // Angle to open the door
    public float doorSpeed = 2f;  // Speed of door opening/closing
    private bool isOpen = false;
    private bool inRange = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    AudioSource doorsound;

    void Start()
    {
        doorsound = GetComponent<AudioSource>();
        // Store the original rotation of the door
        closedRotation = doorHinge.rotation;
        openRotation = Quaternion.Euler(doorHinge.eulerAngles.x, doorHinge.eulerAngles.y + openAngle, doorHinge.eulerAngles.z);
    }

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
        // Check if player is in range and presses the "E" key
        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            doorsound.Play();
            isOpen = !isOpen; // Toggle door state
        }

        // Smoothly rotate the door
        if (isOpen)
        {
            doorHinge.rotation = Quaternion.Slerp(doorHinge.rotation, openRotation, Time.deltaTime * doorSpeed);
        }
        else
        {
            doorHinge.rotation = Quaternion.Slerp(doorHinge.rotation, closedRotation, Time.deltaTime * doorSpeed);
        }
    }

    // Detect when player enters the trigger area
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure the object entering is the player
        {

            interactText.gameObject.SetActive(true); // Show the text when entering the zone
            SetTextAlpha(1f); // Ensure the text is fully visible
            inRange = true;
        }
    }

    // Detect when player exits the trigger area
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            interactText.gameObject.SetActive(false); // Hide the text when leaving the zone
            inRange = false;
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