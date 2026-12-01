
using UnityEngine;
using Random = UnityEngine.Random;

public class WormSpawner : MonoBehaviour
{
    [Header("Spawner settings")]

    public GameObject[] enemyPrefabs;

    public float spawnInterval = 2f;
    public float timer = 0f;

    [Header("Spawn Area")]

    public float minX = -13f;
    public float maxX = 13f;
    public float minY = -7f;
    public float maxY = 5f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefabs.Length == 0) return;

        GameObject enemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        Vector2 spawnPos = new Vector2(randomX, randomY);

        Instantiate(enemy, spawnPos, Quaternion.identity);
    }
}
