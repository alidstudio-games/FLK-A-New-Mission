using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private Health health;
    private GameManager gameManager;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        health = GetComponent<Health>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnHealthDepleted += HandleDeath;
    }

    private void HandleDeath()
    {
        if (animator != null)
        {
            animator.enabled = false;
        }

        if (gameManager != null)
        {
            gameManager.HandlePlayerDeath();
        }
    }

    private void OnDisable()
    {
        if(health != null)
            health.OnHealthDepleted -= HandleDeath;
    }
}
