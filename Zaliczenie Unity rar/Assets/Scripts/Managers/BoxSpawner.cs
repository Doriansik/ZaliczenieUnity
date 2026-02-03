using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] boxPrefabsArray;
    [SerializeField] private float minTimeBetweenSpawn;
    [SerializeField] private float maxTimeBetweenSpawn;
    [SerializeField] private Collider spawnArea;

    private float timer;
    private float nextSpawnTime;

    private void Awake()
    {
        SetNextSpawnTime();
    }

    private void Update()
    {
        Spawner();
    }

    private void Spawner()
    {
        timer += Time.deltaTime;

        if( timer > nextSpawnTime)
        {
            SpawnBox();
            timer = 0;
            SetNextSpawnTime();
        }
    }

    private void SpawnBox()
    {
        int index = Random.Range(0, boxPrefabsArray.Length);

        float centerX = spawnArea.bounds.center.x;
        float maxX = spawnArea.bounds.max.x;
        float randomX = Random.Range(centerX, maxX);

        float randomY = Random.Range(spawnArea.bounds.min.y, spawnArea.bounds.max.y);
        float randomZ = Random.Range(spawnArea.bounds.min.z, spawnArea.bounds.max.z);

        Vector3 spawnPosition = new Vector3(randomX, randomY, randomZ);

        Instantiate(boxPrefabsArray[index], spawnPosition, Quaternion.identity);
    }

    private void SetNextSpawnTime()
    {
        nextSpawnTime = Random.Range(minTimeBetweenSpawn, maxTimeBetweenSpawn);
        Debug.Log("Time spawn is: " + nextSpawnTime);
    }

}
