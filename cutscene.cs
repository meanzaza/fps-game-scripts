using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class Cutscene : MonoBehaviour
{
    public PlayableDirector timeline;
    public GameObject playerCamera;
    public GameObject cutsceneCamera;
    public GameObject enemy;

    public GameObject player;

    private void Awake()
    {
        enemy.SetActive(false);
        cutsceneCamera.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            timeline.Play();

            player.SetActive(false);

            cutsceneCamera.gameObject.SetActive(true);
            playerCamera.GetComponent<AudioListener>().enabled = false;

            playerCamera.gameObject.SetActive(false);
            cutsceneCamera.GetComponent<AudioListener>().enabled = true;

            StartCoroutine(SwitchBackToPlayerCamera());
        }
    }

    private IEnumerator SwitchBackToPlayerCamera()
    {
        yield return new WaitForSeconds(14);

        player.SetActive(true);

        playerCamera.gameObject.SetActive(true);
        cutsceneCamera.GetComponent<AudioListener>().enabled = false;

        playerCamera.GetComponent<AudioListener>().enabled = true;
        cutsceneCamera.gameObject.SetActive(false);

        enemy.SetActive(true);

        Destroy(gameObject);
    }

}
