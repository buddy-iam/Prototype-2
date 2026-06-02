using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBoundaryLimit = 35.0f;
    public float bottomBoundaryLimit = -15.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // if any object go past player view it'll destroyed
        if (transform.position.z > topBoundaryLimit) { 
            Destroy(gameObject);
        } else if (transform.position.z < bottomBoundaryLimit) {
            Debug.Log("Game Over");
            Destroy(gameObject);
        }
    }
}
