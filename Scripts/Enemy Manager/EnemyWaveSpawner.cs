using UnityEngine;
using System.Collections;

public class EnemyWaveSpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public float minSpawnInterval;  // Reduced from 2f
    public float maxSpawnInterval;  // Reduced from 3f
    public float spawnY; // Y position to spawn enemies
    public float spawnMargin; // Margin from screen edges

    private float screenWidth;

    void Start()
    {
        CalculateScreenBounds();
        StartCoroutine(SpawnRoutine());
    }

    void CalculateScreenBounds()
    {
        float screenRatio = (float)Screen.width / Screen.height;
        float orthographicSize = Camera.main.orthographicSize;
        screenWidth = orthographicSize * screenRatio;
    }

    IEnumerator SpawnRoutine()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            yield break;

        while (true)
        {
            float spawnDelay = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(spawnDelay);

            if (enemyPrefabs != null && enemyPrefabs.Length > 0)
            {
                GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
                float maxX = screenWidth - spawnMargin;
                float minX = -screenWidth + spawnMargin;
                float x = Random.Range(minX, maxX);
                Vector3 pos = new Vector3(x, spawnY, 0f);
                Instantiate(enemyPrefab, pos, Quaternion.identity);
            }
        }
    }
}