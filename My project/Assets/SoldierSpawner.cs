using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoldierSpawner : MonoBehaviour
{   
    [SerializeField] private GameObject soldierPrefab;
    [SerializeField] private Vector2 spawnArea; // Width and Height of spawn area
    [SerializeField] private float minSpawnTime = 1f;
    [SerializeField] private float maxSpawnTime = 4f;

  
    void Start()
    {
        StartCoroutine(SpawnCoins());
    }

    IEnumerator SpawnCoins()
    {
        while (true)
        {
            // Random time delay
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));

            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        // Random position within area
        Vector2 spawnPos = new Vector2(
            Random.Range(-spawnArea.x / 2, spawnArea.x / 2),
            Random.Range(-spawnArea.y / 2, spawnArea.y / 2)
        );

        GameObject clone = Instantiate(soldierPrefab, (Vector2)transform.position + spawnPos, Quaternion.identity);
        clone.SetActive(true);
        
    }

    // Visualize spawn area in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, spawnArea);
    }


}
