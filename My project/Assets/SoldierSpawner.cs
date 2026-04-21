using System.Collections;
using UnityEngine;

public class SoldierSpawner : MonoBehaviour
{
    [SerializeField] private GameObject soldierPrefab;
    [SerializeField] private Transform mapTransform;
    [SerializeField] private float minSpawnTime = 1f;
    [SerializeField] private float maxSpawnTime = 4f;

    private Vector2 spawnArea;

    private void Awake()
    {
        if (mapTransform != null)
        {
            spawnArea = new Vector2(mapTransform.localScale.x, mapTransform.localScale.y);
        }
    }

    private void Start()
    {
        StartCoroutine(SpawnSoldiers());
    }

    private IEnumerator SpawnSoldiers()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));
            SpawnSoldier();
        }
    }

    private void SpawnSoldier()
    {
        Vector2 randomOffset = new Vector2(
            Random.Range(-spawnArea.x / 2f, spawnArea.x / 2f),
            Random.Range(-spawnArea.y / 2f, spawnArea.y / 2f)
        );

        Vector2 spawnPosition = (Vector2)mapTransform.position + randomOffset;

        GameObject clone = Instantiate(soldierPrefab, spawnPosition, Quaternion.identity);
        clone.SetActive(true);
    }

    private void OnDrawGizmosSelected()
    {
        if (mapTransform == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(mapTransform.position, new Vector3(mapTransform.localScale.x, mapTransform.localScale.y, 0f));
    }
}