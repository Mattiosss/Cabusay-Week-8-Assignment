using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnY = 6f;
    public float baseSpawnInterval = 1.5f;
    public float minSpawnInterval = 0.5f;
    public float laneOffset = 2f;
    public float difficultyRamp = 0.98f;

    private float nextSpawnTime;

    void Update()
    {
        if (Time.time > nextSpawnTime)
        {
            SpawnObstacle();
            baseSpawnInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval * difficultyRamp);
            nextSpawnTime = Time.time + baseSpawnInterval;
        }
    }

    void SpawnObstacle()
    {
        int lane = Random.Range(0, 3); 
        float xPos = (lane - 1) * laneOffset;
        Vector3 spawnPos = new Vector3(xPos, spawnY, 0);
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}
