using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private float speed = 50f;
    [SerializeField] private float damage = 25f;

    private TeamType teamType;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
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
        Debug.Log($"Hit: {other.gameObject.name}");

        TeamMember teamMember = other.GetComponentInParent<TeamMember>();
        IDamageable damageable = other.GetComponentInParent<IDamageable>();
        bool teamMemberExists = teamMember != null;
        bool damageableExists = damageable != null;

        if (teamMemberExists && damageableExists)
        {
            if (teamMember.Team != teamType)
            {
                damageable.TakeDamage(damage);
            }
            else
            {
                Debug.Log($"Bullet hit a teammate: {other.gameObject.name}");
            }
        }
        else
        {
            if (damageableExists)
            {
                damageable.TakeDamage(damage);
            }
        }

        Deactive();
    }

    private IEnumerator MakeBulletInactive()
    {
        yield return new WaitForSeconds(4f);

        if (gameObject != null)
        {
            Deactive();
        }
    }

    private void Deactive()
    {
        BulletPool.Instance.ReturnBullet(gameObject);
    }

    public void Initialize(TeamType team, float damage)
    {
        this.teamType = team;
        this.damage = damage;
    }
}
