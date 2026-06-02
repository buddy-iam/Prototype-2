using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float horizonatalInput;
    public float playerSpeed = 20.0f;
    public float xRange = 12.0f;

    public GameObject projectileFood;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -xRange) { 
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange) {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        horizonatalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizonatalInput * playerSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) ) {
            Instantiate(projectileFood, transform.position, projectileFood.transform.rotation);
        }

    }
}
