using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance { get; private set; }

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int poolSize = 20;

    private Queue<GameObject> enemyPool;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        enemyPool = new Queue<GameObject>();

        CreateEnemyObjectsForPool();
    }

    private void CreateEnemyObjectsForPool()
    {
        if (enemyPrefab == null)
        {
            return;
        }

        for (int i = 0; i < poolSize; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.SetActive(false);
            enemy.transform.SetParent(transform);
            enemyPool.Enqueue(enemy);

            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

            if (enemyAI != null)
            {
                enemyAI.poolState = EnemyAI.EnemyPoolState.InPool;
            }
        }
    }

    public GameObject EnemyFromPool(Vector3 position, Quaternion rotation)
    {
        if (enemyPool.Count == 0)
        {
            return null;
        }

        GameObject enemy = enemyPool.Dequeue();
        enemy.transform.SetPositionAndRotation(position, rotation);

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            enemyAI.poolState = EnemyAI.EnemyPoolState.InUse;
        }

        enemy.SetActive(true);
        return enemy;
    }

    public void ReturnEnemyToPool(GameObject enemy)
    {
        if (enemy == null)
        {
            return;
        }

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        if (enemyAI != null &&
            enemyAI.poolState == EnemyAI.EnemyPoolState.InUse)
        {
            enemy.SetActive(false);
            enemyPool.Enqueue(enemy);
            enemyAI.poolState = EnemyAI.EnemyPoolState.InPool;
        }
    }
}