using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public event Action BulletFired;

    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.15f;
    private float nextFireTime;

    [SerializeField] private TeamType teamType;
    [SerializeField] private float damage;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shotSound;

    public void Shoot()
    {
        if (firePoint != null)
        {
            Shoot(firePoint.position + firePoint.forward);
        }
    }

    public void Shoot(Vector3 targetPosition)
    {
        if (Time.time < nextFireTime || firePoint == null || BulletPool.Instance == null)
        {
            return;
        }

        Vector3 shotDirection = targetPosition - firePoint.position;
        if (shotDirection.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        nextFireTime = Time.time + fireRate;
        Quaternion bulletRotation = Quaternion.LookRotation(shotDirection);
        BulletPool.Instance.GetBullet(firePoint.position, bulletRotation, teamType, damage);

        if (audioSource != null && shotSound != null)
        {
            audioSource.PlayOneShot(shotSound);
        }

        BulletFired?.Invoke();
    }
}
