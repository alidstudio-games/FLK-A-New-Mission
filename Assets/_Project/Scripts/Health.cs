using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;

        Debug.Log($"Damage taken: {damageAmount}. Current health: {currentHealth}");

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        gameObject.SetActive(false);

        Debug.Log($"{gameObject.name} died!");
    }
}
