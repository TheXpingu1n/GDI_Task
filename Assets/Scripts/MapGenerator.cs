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
    // spawnAheadDistance is the distance from the player at which new planes will be spawned
    // initialPlanes is the number of planes to spawn at the start of the game
    // edgePadding is the distance from the edge of the plane at which coins and enemies will not spawn
    // planeLength is the length of each plane prefab in the z direction

    [Header("Map Settings")]
    [SerializeField] float planeLength = 10f;
    [SerializeField] float edgePadding = 0.65f;
    [SerializeField] int initialPlanes = 8;
    [SerializeField] float spawnAheadDistance = 60f;

    float spawnZ = 0f;
    List<GameObject> activePlanes = new List<GameObject>();

    void Start()
    {
        // Spawn the initial planes
        // The first plane will not spawn any items, but the rest will
        for (int i = 0; i < initialPlanes; i++)
        {
            SpawnPlane(i > 0);
        }
    }

    void Update()
    {
        if (player == null) return;
        // Check if the player is close enough to the end of the last spawned plane to spawn a new one
        if (player.position.z + spawnAheadDistance > spawnZ)
        {
            SpawnPlane(true);
            DeleteOldestPlane();
        }
    }

    void SpawnPlane(bool spawnItems)
    {
        // Randomly select a plane prefab to spawn
        // If the plane is a moving tile, we will not spawn enemies on it
        // We will spawn coins on all planes, but we will not spawn enemies on moving tiles
        // We will also ensure that coins and enemies do not spawn too close to the edge of the plane
        int randomIndex = Random.Range(0, planePrefabs.Length);
        GameObject newPlane = Instantiate(planePrefabs[randomIndex], new Vector3(0, 0, spawnZ), Quaternion.identity);
        Physics.SyncTransforms();
        activePlanes.Add(newPlane);

        if (spawnItems)
        {
            bool isMovingTile = IsMovingTile(newPlane);
            SpawnObjectsOnPlane(newPlane, spawnZ, !isMovingTile);
        }

        spawnZ += planeLength;
    }

    // Checks if the plane or any of its children has the "MovingTile" tag or a TileMover component
    bool IsMovingTile(GameObject tile)
    {
        if (tile.GetComponentInChildren<TileMover>(true) != null)
            return true;

        try
        {
            if (tile.CompareTag("MovingTile"))
                return true;

            Transform[] children = tile.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].CompareTag("MovingTile"))
                    return true;
            }
        }
        catch (UnityException)
        {
            // Ignore if the "MovingTile" tag has not been created yet in Tag Manager
        }

        return false;
    }

    // Spawns coins and enemies on the given plane
    // Coins will spawn randomly along the x-axis of the plane, but not too close to the edges
    // Enemies will spawn randomly along the x-axis of the plane, but not too close to the edges
    // Enemies will spawn near the middle of the plane so they do not visually overlap with the next moving tile
    // Enemies will not spawn on moving tiles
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

        // Spawn a random number of coins (between 1 and 3) on the plane
        // Coins will spawn randomly along the x-axis of the plane, but not too close to the edges
        // Coins will also spawn randomly along the z-axis of the plane, but not too close to the edges
        int coinsToSpawn = Random.Range(1, 4);
        for (int i = 0; i < coinsToSpawn; i++)
        {
            float randX = Random.Range(minX, maxX);
            float randZ = zStart + Random.Range(1f, planeLength - 1f);
            Vector3 coinPos = new Vector3(randX, 0.9f, randZ);
            GameObject coin = Instantiate(coinPrefab, coinPos, coinPrefab.transform.rotation);
            coin.transform.SetParent(tile.transform, true);
            Destroy(coin, 25f);
        }

        // Spawn an enemy with a 70% chance if the tile is not a moving tile
        // The enemy's y position is set to 0.65f to ensure it is above the plane
        // The enemy will be destroyed after 25 seconds to prevent cluttering the scene
        if (canSpawnEnemy && Random.value > 0.3f)
        {
            float randX = Random.Range(minX, maxX);
            float randZ = zStart + Random.Range(planeLength * 0.35f, planeLength * 0.55f);
            Vector3 enemyPos = new Vector3(randX, 0.65f, randZ);
            GameObject enemy = Instantiate(enemyPrefab, enemyPos, Quaternion.identity);
            enemy.transform.SetParent(tile.transform, true);

            EnemyMover enemyMover = enemy.GetComponentInChildren<EnemyMover>();
            if (enemyMover != null)
            {
                enemyMover.SetTileBounds(xBounds.x, xBounds.y);
            }

            Destroy(enemy, 25f);
        }
    }

    // Gets the true visible x bounds of the tile using Renderer bounds intersected with non-trigger Collider bounds
    Vector2 GetTileXBounds(GameObject tile)
    {
        bool hasVis = false;
        float visMin = float.MaxValue;
        float visMax = float.MinValue;

        Renderer[] renderers = tile.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].enabled)
            {
                visMin = Mathf.Min(visMin, renderers[i].bounds.min.x);
                visMax = Mathf.Max(visMax, renderers[i].bounds.max.x);
                hasVis = true;
            }
        }

        bool hasCol = false;
        float colMin = float.MaxValue;
        float colMax = float.MinValue;

        Collider[] colliders = tile.GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].enabled && !colliders[i].isTrigger)
            {
                colMin = Mathf.Min(colMin, colliders[i].bounds.min.x);
                colMax = Mathf.Max(colMax, colliders[i].bounds.max.x);
                hasCol = true;
            }
        }

        if (hasVis && hasCol)
        {
            float tightMin = Mathf.Max(visMin, colMin);
            float tightMax = Mathf.Min(visMax, colMax);
            if (tightMin < tightMax)
                return new Vector2(tightMin, tightMax);
            return new Vector2(visMin, visMax);
        }

        if (hasVis) return new Vector2(visMin, visMax);
        if (hasCol) return new Vector2(colMin, colMax);
        return new Vector2(-2f, 2f);
    }

    // Deletes the oldest plane if there are more than initialPlanes + 2 active planes
    // This ensures that we always have a few planes ahead of the player, but not too many to cause performance issues
    // The +2 is to account for the fact that we spawn a new plane before deleting the oldest one,
    // so we always have at least 2 planes ahead of the player
    void DeleteOldestPlane()
    {
        if (activePlanes.Count > initialPlanes + 2)
        {
            Destroy(activePlanes[0]);
            activePlanes.RemoveAt(0);
        }
    }
}