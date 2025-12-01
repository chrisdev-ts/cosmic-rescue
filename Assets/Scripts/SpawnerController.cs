using System.Collections.Generic;
using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    [Header("Configuración de Spawn")]
    public GameObject[] enemyPrefabs;
    public int maxTotalEnemies;
    public int maxActiveEnemies;

    [Header("Área de Spawn Aleatorio")]
    public Vector2 spawnAreaX = new Vector2(-20, 20);
    public Vector2 spawnAreaZ = new Vector2(-20, 20);
    public float spawnHeightY = 3f;

    private int spawnedCount = 0;

    void Start()
    {
        InvokeRepeating("CreateEnemies", 2f, 6f);
    }

    public void CreateEnemies()
    {
        int activeEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if (spawnedCount >= maxTotalEnemies || activeEnemies >= maxActiveEnemies)
        {
            return;
        }

        int index = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyToSpawn = enemyPrefabs[index];

        float randomX = Random.Range(spawnAreaX.x, spawnAreaX.y);
        float randomZ = Random.Range(spawnAreaZ.x, spawnAreaZ.y);
        Vector3 spawnPosition = new Vector3(randomX, spawnHeightY, randomZ);

        Instantiate(enemyToSpawn, spawnPosition, Quaternion.identity);
        spawnedCount++;
    }
}