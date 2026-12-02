using UnityEngine;
using System.Collections;
public class SpawnHealthPack : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    public float respawnTime = 3f;
    private GameObject currentHealthPack;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnhealthPackNow());

        

    }
    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator SpawnhealthPackNow()
    {
        while (isSpawning == true)
        {
         

            if (currentHealthPack == null)
            {
                Spawn();
            }

            yield return new WaitForSeconds(respawnTime);

        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);
        currentHealthPack = Instantiate(healthPackPrefab, spawnPosition, Quaternion.identity);
    }
}