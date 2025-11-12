using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Hello : MonoBehaviour
{
    int egg = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (egg < 2)
        {
            egg = egg + 1;

            for (int i = 1; i <= 20; i++)
            {
                Debug.Log("egg " + ((egg - 1) * 20 + i));
            }
        }
    }
}

