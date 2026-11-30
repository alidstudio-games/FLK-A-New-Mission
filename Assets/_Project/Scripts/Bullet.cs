using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    private Rigidbody rb;

    [SerializeField] private float speed = 50f;
    [SerializeField] private float damage = 25f;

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

        if (!other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(damage);
            }

            Deactive();
        }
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
        gameObject.SetActive(false);
    }
}
