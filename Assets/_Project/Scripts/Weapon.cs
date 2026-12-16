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

    public void Shoot()
    {
        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            if (BulletPool.Instance != null && firePoint != null)
            {
                BulletPool.Instance.GetBullet(firePoint.position, firePoint.rotation, teamType, damage);
                BulletFired?.Invoke();
            }
        }
    }
}
