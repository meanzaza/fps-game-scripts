using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayWalkSound : MonoBehaviour
{
    AudioSource walkSound;

    // Start is called before the first frame update
    void Start()
    {
        walkSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Check if any of the movement keys are pressed
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            if (!walkSound.isPlaying) // Play sound only if it's not already playing
            {
                walkSound.Play();
            }
        }
        else
        {
            if (walkSound.isPlaying) // Stop the sound when no movement keys are pressed
            {
                walkSound.Stop();
            }
        }
    }
}
