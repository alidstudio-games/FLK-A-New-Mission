using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance { get; private set; }

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int poolSize = 20;
    private Queue<GameObject> enemyPool;
    private EnemyAI enemyAI;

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
        if (enemyPrefab != null)
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject enemy = Instantiate(enemyPrefab);
                enemy.SetActive(false);
                enemy.transform.SetParent(transform);
                enemyPool.Enqueue(enemy);

                enemyAI = enemy.GetComponent<EnemyAI>();

                if (enemyAI != null)
                {
                    enemyAI.poolState = EnemyAI.EnemyPoolState.InPool;
                }
            }
        }
    }

    public GameObject EnemyFromPool(Vector3 position, Quaternion rotation)
    {
        if (enemyPool.Count > 0)
        {
            GameObject enemy = enemyPool.Dequeue();
            enemy.transform.SetPositionAndRotation(position, rotation);

            enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.poolState = EnemyAI.EnemyPoolState.InUse;
            }

            enemy.SetActive(true);

            return enemy;
        }
        else
            return null;
    }

    public void ReturnEnemyToPool(GameObject enemy)
    {
        if(enemy != null)
        {
            enemyAI = enemy.GetComponent<EnemyAI>();
        }
        else
            enemyAI = null;

        if (enemyAI != null && enemy != null && enemyAI.poolState == EnemyAI.EnemyPoolState.InUse)
        {
            enemy.SetActive(false);
            enemyPool.Enqueue(enemy);
            enemyAI.poolState = EnemyAI.EnemyPoolState.InPool;
        }
    }
}
