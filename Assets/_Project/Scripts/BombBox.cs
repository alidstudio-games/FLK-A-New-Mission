using UnityEngine;

public class BombBox : MonoBehaviour
{
    private BombBoxState currentState;
    private Health health;

    private enum BombBoxState
    {
        Idle,
        Exploding,
        Destroyed
    }

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        if(health != null)
            health.OnHealthDepleted += Explode;
    }

    private void Start()
    {
        currentState = BombBoxState.Idle;
    }

    public void Explode()
    {
        if (currentState == BombBoxState.Idle)
        {
            currentState = BombBoxState.Exploding;
            // Add explosion logic here (e.g., play animation, apply damage, etc.)
            Debug.Log("BombBox is exploding!");
        }
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnHealthDepleted -= Explode;
    }
}
