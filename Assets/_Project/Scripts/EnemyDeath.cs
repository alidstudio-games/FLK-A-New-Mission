using UnityEngine;

public class EnemyDeath : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnHealthDepleted += HandleDeath;
    }

    private void HandleDeath()
    {
        Debug.Log($"{gameObject.name} has died!");
        EnemyPool.Instance.ReturnEnemyToPool(gameObject);
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnHealthDepleted -= HandleDeath;
    }
}
