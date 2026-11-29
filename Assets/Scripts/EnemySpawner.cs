using System.Collections.Generic;
using UnityEngine;

// EnemySpawner: the PORTAL. A fixed object (it never moves) that creates a new enemy
// every "spawnInterval" seconds. "maxAlive" stops it from filling the level with enemies.
public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;    // drag the Enemy prefab here
    public Transform spawnPoint;      // where enemies appear (just above the floor, on the NavMesh)
    public float spawnInterval = 5f;  // 1 enemy every 5 seconds
    public int maxAlive = 4;          // max enemies from THIS portal alive at the same time

    List<GameObject> spawnedEnemies = new List<GameObject>();
    float timer;

    void Update()
    {
        timer += Time.deltaTime; // count up the seconds

        if (timer >= spawnInterval)
        {
            timer = 0f;

            // Destroyed enemies become "null", so remove them from the list before counting.
            spawnedEnemies.RemoveAll(enemy => enemy == null);

            if (spawnedEnemies.Count < maxAlive)
            {
                GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
                spawnedEnemies.Add(newEnemy);
            }
        }
    }
}
