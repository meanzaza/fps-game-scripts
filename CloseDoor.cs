using UnityEngine;

public class CloseDoor : MonoBehaviour
{
    public GameObject door; // Assign the door GameObject in the Inspector
    public GameObject replaceDoor;

    private void Awake()
    {
        replaceDoor.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            replaceDoor.SetActive(true);
            Destroy(door); // Destroy the Door script component
            Debug.Log("Door script destroyed.");
            Destroy(gameObject);
        }
    }
}
