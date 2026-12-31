using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private float speed = 50f;

    private float damage;
    private TeamType teamType;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        rb.linearVelocity = transform.forward * speed;
        StartCoroutine(MakeBulletInactive());
    }

    private void OnDisable()
    {
        rb.linearVelocity = Vector3.zero;
        StopAllCoroutines();
    }

    private void OnTriggerEnter(Collider other)
    {
        TeamMember teamMember = other.GetComponentInParent<TeamMember>();
        IDamageable damageable = other.GetComponentInParent<IDamageable>();

        if (teamMember != null && damageable != null)
        {
            if (teamMember.Team != teamType)
            {
                damageable.TakeDamage(damage);
            }
            // Bir jamoa a'zosi o'qidan zarar olmaydi.
        }
        else if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }

        Deactive();
    }

    private IEnumerator MakeBulletInactive()
    {
        yield return new WaitForSeconds(4f);
        Deactive();
    }

    private void Deactive()
    {
        BulletPool.Instance.ReturnBullet(gameObject);
    }

    public void Initialize(TeamType team, float damage)
    {
        teamType = team;
        this.damage = damage;
    }
}
