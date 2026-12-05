using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    public event System.Action OnHealthDepleted;

    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private BombBox bombBox;

    void Awake()
    {
        bombBox = GetComponent<BombBox>();
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;

        Debug.Log($"Damage taken: {damageAmount}. Current health: {currentHealth}");

        CheckObjectLifePoint();
    }

    private void CheckObjectLifePoint()
    {
        if (currentHealth <= 0f)
        {
            OnHealthDepleted?.Invoke();

            Die();
        }
    }

    private void Die()
    {
        gameObject.SetActive(false);

        Debug.Log($"{gameObject.name} died!");
    }
}
