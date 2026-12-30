using UnityEngine;

public class BombBox : MonoBehaviour
{
    private enum BombBoxState
    {
        Idle,
        Destroyed
    }

    private BombBoxState currentState;
    private Health health;

    [SerializeField] private ParticleSystem explosionEffect;

    private void Awake()
    {
        health = GetComponent<Health>();
        currentState = BombBoxState.Idle;
    }

    private void OnEnable()
    {
        currentState = BombBoxState.Idle;

        if (health != null)
        {
            health.OnHealthDepleted += Explode;
        }
    }

    public void Explode()
    {
        if (currentState != BombBoxState.Idle)
        {
            return;
        }

        currentState = BombBoxState.Destroyed;

        if (health != null)
        {
            health.OnHealthDepleted -= Explode;
        }

        if (explosionEffect != null)
        {
            ParticleSystem effectInstance = Instantiate(
                explosionEffect,
                transform.position,
                explosionEffect.transform.rotation);

            ParticleSystem[] particleSystems = effectInstance.GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem particleSystem in particleSystems)
            {
                ParticleSystem.MainModule main = particleSystem.main;
                main.loop = false;
                main.playOnAwake = false;
            }

            effectInstance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            effectInstance.Play(true);
            Destroy(effectInstance.gameObject, 8f);
        }
        else
        {
            Debug.LogError("BombBox: Explosion Effect prefab is not assigned.", this);
        }

        Destroy(gameObject);
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnHealthDepleted -= Explode;
        }
    }
}
