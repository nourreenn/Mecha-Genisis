using System.Collections.Generic;
using UnityEngine;

public class DemonSpawner : MonoBehaviour
{
    public GameObject demonPrefab;
    public Transform player;
    public float spawnRadius = 20f;
    public float initialSpawnInterval = 10f;
    public float minSpawnInterval = 1f;
    public float spawnAcceleration = 0.95f;
    public int maxDemonsAlive = 10; // optional cap

    private float nextSpawnTime;
    private float currentInterval;
    private List<GameObject> demons = new List<GameObject>();

    void Start()
    {
        currentInterval = initialSpawnInterval;
        nextSpawnTime = Time.time + currentInterval;
    }

    void Update()
    {

        demons.RemoveAll(d => d == null);

        if (Time.time >= nextSpawnTime && demons.Count < maxDemonsAlive)
        {
            SpawnDemon();
            currentInterval *= spawnAcceleration;
            currentInterval = Mathf.Max(currentInterval, minSpawnInterval);
            nextSpawnTime = Time.time + currentInterval;
        }
    }

    void SpawnDemon()
    {
        if (demonPrefab == null || player == null) return;

        Vector3 randomPos = player.position + Random.insideUnitSphere * spawnRadius;
        randomPos.y = player.position.y;

        GameObject demon = Instantiate(demonPrefab, randomPos, Quaternion.identity);
        demons.Add(demon);

        Demon demonScript = demon.GetComponent<Demon>();
        if (demonScript != null)
        {
            demonScript.Player = player.gameObject;
        }
    }
}
