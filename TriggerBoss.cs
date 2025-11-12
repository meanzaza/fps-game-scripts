using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TriggerBoss : MonoBehaviour
{
    public PlayableDirector timeline;
    public GameObject playerCamera;
    public GameObject cutsceneCamera1;
    public GameObject enemy;
    public GameObject boss;
    public GameObject player;


    private void Awake()
    {
        enemy.SetActive(false);
        boss.SetActive(false);
        cutsceneCamera1.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            timeline.Play();

            player.SetActive(false);

            cutsceneCamera1.gameObject.SetActive(true);
            playerCamera.GetComponent<AudioListener>().enabled = false;

            playerCamera.gameObject.SetActive(false);
            cutsceneCamera1.GetComponent<AudioListener>().enabled = true;

            StartCoroutine(SwitchBackToPlayerCamera());
        }
    }

    private IEnumerator SwitchBackToPlayerCamera()
    {
        yield return new WaitForSeconds(9); // Adjust this time if necessary

        player.SetActive(true);

        playerCamera.gameObject.SetActive(true);
        cutsceneCamera1.GetComponent<AudioListener>().enabled = false;

        playerCamera.GetComponent<AudioListener>().enabled = true;
        cutsceneCamera1.gameObject.SetActive(false);

        enemy.SetActive(true);
        boss.SetActive(true);
        // Re-enable player movement after cutscene


        Destroy(gameObject); // Destroy the trigger to prevent replaying the cutscene
    }
}
