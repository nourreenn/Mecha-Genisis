using System.Collections.Generic;
using UnityEngine;

public class GemSpawner : MonoBehaviour
{
    public GameObject gemPrefab;
    public Transform player;
    public float spawnRadius = 20f;
    public float initialSpawnInterval = 10f;
    public float minSpawnInterval = 1f;
    public float spawnAcceleration = 1.5f;
    public int maxGemsAlive = 20; // optional cap

    private float nextSpawnTime;
    private float currentInterval;
    private List<GameObject> gems = new List<GameObject>();

    void Start()
    {
        currentInterval = initialSpawnInterval;
        nextSpawnTime = Time.time + currentInterval;
    }

    void Update()
    {

        gems.RemoveAll(d => d == null);

        if (Time.time >= nextSpawnTime && gems.Count < maxGemsAlive)
        {
            SpawnGem();
            currentInterval *= spawnAcceleration;
            currentInterval = Mathf.Max(currentInterval, minSpawnInterval);
            nextSpawnTime = Time.time + currentInterval;
        }
    }

    void SpawnGem()
    {
        if (gemPrefab == null || player == null) return;

        Vector3 randomPos = player.position + Random.insideUnitSphere * spawnRadius;
        randomPos.y = 1.25f;

        GameObject gem = Instantiate(gemPrefab, randomPos, Quaternion.identity);
        gems.Add(gem);

    }
}
