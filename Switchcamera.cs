using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switchcamera : MonoBehaviour
{
    public Camera playerCamera;
    public Camera cutsceneCamera;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCamera.enabled = false;
            cutsceneCamera.enabled = true;

            StartCoroutine(SwitchBackToPlayerCamera());
        }
    }

    IEnumerator SwitchBackToPlayerCamera()
    {
        yield return new WaitForSeconds(8);
        cutsceneCamera.enabled = false;
        playerCamera.enabled = true;
    }
}
