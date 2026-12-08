using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private EnemyPool enemyPool;

    [SerializeField] private float xRange = 73f;
    [SerializeField] private float spawnHeight = 1.5f;
    [SerializeField] private float zRange = 73f;
    [SerializeField] private LayerMask obstacleLayer; // Faqat to'siq va dushmanlar qatlamini tanlang

    private const float maxRotation = 360f;
    private const int maxSpawnAttempts = 30; // Cheksiz siklning oldini olish uchun limit

    private void Awake()
    {
        enemyPool = FindAnyObjectByType<EnemyPool>();
    }

    private void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (enemyPool == null) return;

        enemyPool.EnemyFromPool(SpawnPosition(), EnemyRotation());
    }

    private Vector3 SpawnPosition()
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector3 randomPosition = GetRandomPosition();

            if (IsLocationSuitable(randomPosition))
            {
                return randomPosition;
            }
        }

        Debug.LogWarning("Could not find a suitable spawn position after " + maxSpawnAttempts + " attempts. Spawning at default position.");
        return new Vector3(0f, spawnHeight, 0f);
    }

    private Vector3 GetRandomPosition()
    {
        float xRandomRange = Random.Range(-xRange, xRange);
        float zRandomRange = Random.Range(-zRange, zRange);

        return new Vector3(xRandomRange, spawnHeight, zRandomRange);
    }

    private bool IsLocationSuitable(Vector3 position)
    {
        return !Physics.CheckSphere(position, 1f, obstacleLayer);
    }

    private Quaternion EnemyRotation()
    {
        float yRandomRotation = Random.Range(0f, maxRotation);
        return Quaternion.Euler(0f, yRandomRotation, 0f);
    }
}
