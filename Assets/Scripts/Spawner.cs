using System;
using System.Collections; // Required for Coroutines
using UnityEngine;

public partial class Spawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public GameManager gameManager;

    [Header("Spawn Settings")]
    public float spawnInterval = 0.5f; // Seconds between spawns
    public float targetLifetime = 2f; // How long spheres last

    [Header("Spawn Area Settings")]
    public Vector3 spawnAreaCenter;
    public Vector2 spawnAreaSize;
    public float wallZ = 10f;

    void Start()
    {
        gameManager = GameObject.FindAnyObjectByType<GameManager>();
        // Start the infinite spawning loop
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while ( true )
        {
            SpawnTarget();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    public void SpawnTarget()
    {
        if (gameManager.isGameActive && !gameManager.isPaused)
        {
            float randomX = UnityEngine.Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2);
            float randomY = UnityEngine.Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2);

            Vector3 spawnPosition = new Vector3(randomX, randomY, wallZ) + spawnAreaCenter;

            // Create the object and store a reference to it
            GameObject newTarget = Instantiate(targetPrefab, spawnPosition, Quaternion.identity);

            // Tell Unity to destroy this specific object after 'targetLifetime' seconds
            Destroy(newTarget, targetLifetime);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(spawnAreaCenter + new Vector3(0, 0, wallZ), new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0.1f));
    }

    public void ClearExistingTargets()
    {
        GameObject[] targets = GameObject.FindGameObjectsWithTag("Target");
        foreach (GameObject t in targets)
        {
            Destroy(t);
        }
    }
}
