using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private EnemyPool enemyPool;
    private EnemyDeath[] enemyDeath;

    [SerializeField] private float xRange = 73f;
    [SerializeField] private float spawnHeight = 1.5f;
    [SerializeField] private float zRange = 73f;
    [SerializeField] private LayerMask obstacleLayer;

    private const float maxRotation = 360f;
    private const int maxSpawnAttempts = 30;

    [SerializeField] private int spawnCount = 1;
    private int defeatedEnemiesCount = 0;

    private bool allEnemiesDefeated;
    private bool hasReachedToMaxEnemies;
    private int maxEnemies = 20;

    private void Awake()
    {
        enemyPool = FindAnyObjectByType<EnemyPool>();
    }

    private void OnEnable()
    {
        allEnemiesDefeated = false;
        
        if (enemyPool != null)
        {
            enemyDeath = new EnemyDeath[maxEnemies];
        }
    }

    private void Start()
    {
        SpawnEnemy();
    }

    private void Update()
    {
        if (enemyDeath == null || enemyDeath.Length == 0)
        {
            return;
        }

        foreach (var enemyD in enemyDeath)
        {
            if(enemyD == null)
            {
                continue;
            }

            if (enemyD.HasEnemyDied() && !enemyD.deathAlreadyCounted)
            {
                enemyD.deathAlreadyCounted = true;

                defeatedEnemiesCount++;
                Debug.Log($"Defeated Enemies Count: {defeatedEnemiesCount}");

                if (spawnCount == defeatedEnemiesCount)
                {
                    allEnemiesDefeated = true;

                    if (spawnCount < maxEnemies)
                    {
                        hasReachedToMaxEnemies = false;
                    }
                }
            }
        }

        if (allEnemiesDefeated && !hasReachedToMaxEnemies)
        {
            enemyDeath = new EnemyDeath[maxEnemies];

            if (spawnCount < maxEnemies)
            {
                spawnCount++; // Increase the spawn count for the next wave
            }
            else if (spawnCount == maxEnemies)
            {
                hasReachedToMaxEnemies = true;
                return;
            }

            Debug.Log("All enemies defeated. Spawning new enemies.");
            defeatedEnemiesCount = 0;
            SpawnEnemy();

            allEnemiesDefeated = false;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPool == null) return;

        if (spawnCount > 0)
        {
            for (int i = 0; i < spawnCount; i++)
            {
                GameObject enemy = enemyPool.EnemyFromPool(SpawnPosition(), EnemyRotation());

                if (enemy != null)
                {
                    enemyDeath[i] = enemy.GetComponent<EnemyDeath>();
                }
            }
        }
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
