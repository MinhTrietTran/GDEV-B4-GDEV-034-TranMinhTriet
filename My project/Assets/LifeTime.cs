using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeTime : MonoBehaviour
{
    // Start is called before the first frame update
   [SerializeField] private float minLifetime = 4f;
    [SerializeField] private float maxLifetime = 10f;

    void Start()
    {
        // Randomly destroy the coin between min and max time
        float lifetime = Random.Range(minLifetime, maxLifetime);
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Add score here
            Destroy(gameObject); // Pick up immediately
        }
    }

}
