using UnityEngine;

public class StopSpawner : MonoBehaviour
{
    public SpawnEnemy spawnEnemy;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawnEnemy.isSpawning = false;

            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

            foreach (GameObject enemy in enemies)
            {
                Destroy(enemy);
            }
        }
    }
}
