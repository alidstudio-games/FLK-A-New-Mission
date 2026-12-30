using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    public event System.Action<float> OnHealthChanged;

    public float CurrentHealth => currentHealth;

    public event System.Action OnHealthDepleted;
    private LifeState lifeState;

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private void OnEnable()
    {
        lifeState = LifeState.Alive;

        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }

    public void TakeDamage(float damageAmount)
    {
        if (lifeState != LifeState.Alive) return;

        if (currentHealth < damageAmount)
            currentHealth = 0f;
        else 
            currentHealth -= damageAmount;

        Debug.Log($"Damage taken: {damageAmount}. Current health: {currentHealth}");

        OnHealthChanged?.Invoke(currentHealth);

        CheckObjectLifePoint();
    }

    private void CheckObjectLifePoint()
    {
        if (currentHealth <= 0f)
        {
            lifeState = LifeState.Dead;

            OnHealthDepleted?.Invoke();
        }
    }
}
