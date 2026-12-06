using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private Health health;
    private GameManager gameManager;

    private void Awake()
    {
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
        Debug.Log("Player has died!");

        if (gameManager != null)
        {
            gameManager.isGameOver = true;
        }
    }

    private void OnDisable()
    {
        if(health != null)
            health.OnHealthDepleted -= HandleDeath;
    }
}
