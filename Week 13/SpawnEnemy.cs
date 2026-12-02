using UnityEngine;
using System.Collections;

public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRangeX;
    public float spawnRangeY;

    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnEnemyNow());
    }

    void Update()
    {

    }

    IEnumerator SpawnEnemyNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(1f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY, 0f);

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
