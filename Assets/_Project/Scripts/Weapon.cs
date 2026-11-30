using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.15f;
    private float nextFireTime;

    public void Shoot()
    {
        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            if (BulletPool.Instance != null && firePoint != null)
            {
                BulletPool.Instance.GetBullet(firePoint.position, firePoint.rotation);
            }
        }
    }
}
