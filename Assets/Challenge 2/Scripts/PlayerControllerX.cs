using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    private float spawnDuration = 2.0f;
    private float previous;
    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (Input.GetKeyDown(KeyCode.Space) && (Time.time > previous + spawnDuration ))
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
            previous = Time.time;
        }
    }
}
