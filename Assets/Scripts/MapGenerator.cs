using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform player;
    [SerializeField] GameObject[] planePrefabs;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] GameObject enemyPrefab;

    [Header("Map Settings")]
    [SerializeField] float planeLength = 10f;
    [SerializeField] float edgePadding = 0.6f;
    [SerializeField] int initialPlanes = 8;
    [SerializeField] float spawnAheadDistance = 60f;

    float spawnZ = 0f;
    List<GameObject> activePlanes = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < initialPlanes; i++)
        {
            SpawnPlane(i > 0);
        }
    }

    void Update()
    {
        if (player == null) return;

        if (player.position.z + spawnAheadDistance > spawnZ)
        {
            SpawnPlane(true);
            DeleteOldestPlane();
        }
    }

    void SpawnPlane(bool spawnItems)
    {
        int randomIndex = Random.Range(0, planePrefabs.Length);
        GameObject newPlane = Instantiate(planePrefabs[randomIndex], new Vector3(0, 0, spawnZ), Quaternion.identity);
        activePlanes.Add(newPlane);

        if (spawnItems)
        {
            bool isMovingTile = newPlane.name.Contains("Mover") || newPlane.GetComponentInChildren<TileMover>() != null;
            SpawnObjectsOnPlane(newPlane, spawnZ, !isMovingTile);
        }

        spawnZ += planeLength;
    }

    void SpawnObjectsOnPlane(GameObject tile, float zStart, bool canSpawnEnemy)
    {
        Vector2 xBounds = GetTileXBounds(tile);
        float minX = xBounds.x + edgePadding;
        float maxX = xBounds.y - edgePadding;

        if (minX > maxX)
        {
            float center = (xBounds.x + xBounds.y) / 2f;
            minX = center;
            maxX = center;
        }

        int coinsToSpawn = Random.Range(1, 4);
        for (int i = 0; i < coinsToSpawn; i++)
        {
            float randX = Random.Range(minX, maxX);
            float randZ = zStart + Random.Range(1f, planeLength - 1f);
            Vector3 coinPos = new Vector3(randX, 0.9f, randZ);
            GameObject coin = Instantiate(coinPrefab, coinPos, coinPrefab.transform.rotation);
            Destroy(coin, 25f);
        }

        if (canSpawnEnemy && Random.value > 0.3f)
        {
            float randX = Random.Range(minX, maxX);
            float randZ = zStart + Random.Range(2f, planeLength - 2f);
            Vector3 enemyPos = new Vector3(randX, 0.65f, randZ);
            GameObject enemy = Instantiate(enemyPrefab, enemyPos, Quaternion.identity);

            EnemyMover mover = enemy.GetComponent<EnemyMover>();
            if (mover != null)
            {
                mover.SetTileBounds(xBounds.x, xBounds.y);
            }

            Destroy(enemy, 25f);
        }
    }

    Vector2 GetTileXBounds(GameObject tile)
    {
        Collider col = tile.GetComponentInChildren<Collider>();
        if (col != null)
        {
            return new Vector2(col.bounds.min.x, col.bounds.max.x);
        }
        return new Vector2(-2f, 2f);
    }

    void DeleteOldestPlane()
    {
        if (activePlanes.Count > initialPlanes + 2)
        {
            Destroy(activePlanes[0]);
            activePlanes.RemoveAt(0);
        }
    }
}