using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    private Health health;
    private bool isDead;
    public bool deathAlreadyCounted;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        isDead = false;
        deathAlreadyCounted = false;

        if (health != null)
        {
            health.OnHealthDepleted += HandleDeath;
        }
    }

    private void HandleDeath()
    {
        Debug.Log($"{gameObject.name} has died!");
        isDead = true;
        EnemyPool.Instance.ReturnEnemyToPool(gameObject);
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnHealthDepleted -= HandleDeath;
        }
    }

    public bool HasEnemyDied()
    {
        return isDead;
    }
}
