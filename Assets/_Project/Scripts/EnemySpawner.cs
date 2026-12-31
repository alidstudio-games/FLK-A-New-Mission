using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameManager gameManager;
    private EnemyPool enemyPool;
    private EnemyDeath[] enemyDeath;

    [SerializeField] private float xRange = 73f;
    [SerializeField] private float zRange = 73f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float minSpawnDistance = 30f;
    [SerializeField] private Transform player;

    private const float MaxRotation = 360f;
    private const int MaxSpawnAttempts = 30;
    private const int IncreasingNumberOfEnemies = 2;
    private const string CurrentLevelKey = "CurrentLevel";

    [SerializeField] private int spawnCount = 1;
    [SerializeField] private int maxEnemies = 40;
    [SerializeField] private int maxLevel = 20;

    private int spawnedEnemiesThisWave;
    private int defeatedEnemiesCount;
    private int playerLV = 1;

    private bool allEnemiesDefeated;
    private bool hasReachedToMaxLevel;
    private bool isWaitingForContinue;

    private static int pendingRetryLevel;

    public static void PrepareRetry(int level)
    {
        pendingRetryLevel = level;
    }

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        enemyPool = FindAnyObjectByType<EnemyPool>();

        if (pendingRetryLevel > 0)
        {
            playerLV = pendingRetryLevel;

            spawnCount = Mathf.Min(
                1 + (playerLV - 1) * IncreasingNumberOfEnemies,
                maxEnemies
            );

            pendingRetryLevel = 0;
        }
    }

    private void OnEnable()
    {
        allEnemiesDefeated = false;
        hasReachedToMaxLevel = false;
        isWaitingForContinue = false;

        if (gameManager != null)
        {
            gameManager.ManageDefeatedEnemiesCount(0);
            gameManager.ManageSpawnedEnemiesCount(0);
            gameManager.ManageLevelCount(playerLV);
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

        foreach (EnemyDeath enemyD in enemyDeath)
        {
            if (enemyD == null)
            {
                continue;
            }

            if (enemyD.HasEnemyDied() && !enemyD.deathAlreadyCounted)
            {
                enemyD.deathAlreadyCounted = true;
                defeatedEnemiesCount++;

                if (gameManager != null)
                {
                    gameManager.ManageDefeatedEnemiesCount(
                        defeatedEnemiesCount
                    );
                }

            }
        }

        if (spawnedEnemiesThisWave > 0 &&
            defeatedEnemiesCount >= spawnedEnemiesThisWave)
        {
            allEnemiesDefeated = true;
        }

        if (!allEnemiesDefeated || hasReachedToMaxLevel)
        {
            return;
        }

        if (playerLV >= maxLevel)
        {
            hasReachedToMaxLevel = true;

            if (gameManager != null)
            {
                gameManager.ShowVictoryPanel();
            }
            else
            {
                Debug.LogError("GameManager topilmadi.", this);
            }

            return;
        }

        if (isWaitingForContinue)
        {
            return;
        }

        if (gameManager == null)
        {
            Debug.LogError("GameManager topilmadi.", this);
            return;
        }

        isWaitingForContinue = true;
        gameManager.ShowLevelUpPanel(playerLV + 1);
    }

    public void ContinueToNextLevel()
    {
        if (!isWaitingForContinue)
        {
            return;
        }

        isWaitingForContinue = false;
        playerLV++;

        spawnCount = Mathf.Min(
            1 + (playerLV - 1) * IncreasingNumberOfEnemies,
            maxEnemies
        );

        defeatedEnemiesCount = 0;
        allEnemiesDefeated = false;

        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (enemyPool == null)
        {
            Debug.LogError("EnemyPool topilmadi.", this);
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player havolasi Inspector’da belgilanmagan.", this);
            return;
        }

        // Har bir yangi daraja boshlanganda uning raqamini saqlaydi.
        PlayerPrefs.SetInt(CurrentLevelKey, playerLV);
        PlayerPrefs.Save();

        int enemiesToSpawn = Mathf.Min(spawnCount, maxEnemies);

        enemyDeath = new EnemyDeath[enemiesToSpawn];
        spawnedEnemiesThisWave = 0;

        if (gameManager != null)
        {
            gameManager.ManageDefeatedEnemiesCount(0);
            gameManager.ManageSpawnedEnemiesCount(0);
            gameManager.ManageLevelCount(playerLV);
        }

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            if (!TryGetSpawnPosition(out Vector3 spawnPosition))
            {
                Debug.LogWarning(
                    $"Mos spawn nuqtasi topilmadi. Urinishlar soni: {MaxSpawnAttempts}.",
                    this
                );

                break;
            }

            GameObject enemy = enemyPool.EnemyFromPool(
                spawnPosition,
                EnemyRotation()
            );

            if (enemy == null)
            {
                Debug.LogWarning("EnemyPool’dan Enemy olinmadi.", this);
                continue;
            }

            EnemyDeath death = enemy.GetComponent<EnemyDeath>();

            if (death == null)
            {
                Debug.LogError(
                    "Enemy obyektida EnemyDeath komponenti yo‘q.",
                    enemy
                );

                continue;
            }

            enemyDeath[i] = death;
            spawnedEnemiesThisWave++;

            if (gameManager != null)
            {
                gameManager.ManageSpawnedEnemiesCount(
                    spawnedEnemiesThisWave
                );
            }
        }
    }

    private bool TryGetSpawnPosition(out Vector3 spawnPosition)
    {
        spawnPosition = default;

        for (int i = 0; i < MaxSpawnAttempts; i++)
        {
            Vector3 candidate = GetRandomPosition();

            if (IsLocationSuitable(candidate))
            {
                spawnPosition = candidate;
                return true;
            }
        }

        return false;
    }

    private Vector3 GetRandomPosition()
    {
        float x = Random.Range(-xRange, xRange);
        float z = Random.Range(-zRange, zRange);

        return new Vector3(x, 0f, z);
    }

    private bool IsLocationSuitable(Vector3 position)
    {
        float dx = position.x - player.position.x;
        float dz = position.z - player.position.z;

        bool farEnough =
            dx * dx + dz * dz >= minSpawnDistance * minSpawnDistance;

        bool noObstacle =
            !Physics.CheckSphere(position, 1f, obstacleLayer);

        return farEnough && noObstacle;
    }

    private Quaternion EnemyRotation()
    {
        float yRandomRotation = Random.Range(0f, MaxRotation);
        return Quaternion.Euler(0f, yRandomRotation, 0f);
    }
}
