using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RandomEnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    [Tooltip("How many enemies to spawn total")]
    public int enemiesToSpawn = 10;
    [Tooltip("LayerMask that defines what the ray can hit (usually ground)")]
    public LayerMask groundMask = Physics.DefaultRaycastLayers;
    [Tooltip("Maximum vertical offset from the hit point (helpful for uneven terrain)")]
    public float heightOffset = 0.1f;

    // The BoxCollider defines the 2‑D spawn area (X‑Z). Keep it as a trigger.
    private BoxCollider spawnArea;

    private void Awake()
    {
        spawnArea = GetComponent<BoxCollider>();
        spawnArea.isTrigger = true;
    }

    private void Start()
    {
        for (int i = 0; i < enemiesToSpawn; i++)
            SpawnOneEnemy();
    }

    private void SpawnOneEnemy()
    {
        // Random point inside the box collider (local space)
        Vector3 localRandom = new Vector3(
            Random.Range(-spawnArea.size.x / 2f, spawnArea.size.x / 2f),
            0f,
            Random.Range(-spawnArea.size.z / 2f, spawnArea.size.z / 2f));

        // Transform to world space
        Vector3 worldPos = transform.TransformPoint(localRandom);

        // Raycast downwards to find the ground
        if (Physics.Raycast(worldPos + Vector3.up * 20f, Vector3.down, out RaycastHit hit, 40f, groundMask))
        {
            Vector3 spawnPos = hit.point + Vector3.up * heightOffset;
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning($"RandomEnemySpawner: No ground found under {worldPos}. Enemy not spawned.");
        }
    }

#if UNITY_EDITOR
    // Draw the spawn area in the Scene view
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 1f, 0.2f);
        Gizmos.DrawCube(transform.position, GetComponent<BoxCollider>()?.size ?? Vector3.one);
    }
#endif
}
