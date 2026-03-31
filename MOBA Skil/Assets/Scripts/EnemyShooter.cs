using UnityEngine;

[RequireComponent(typeof(EnemyStats))]
public class EnemyShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    
    private EnemyStats stats;
    private float nextFireTime = 0f;

    void Start()
    {
        stats = GetComponent<EnemyStats>();
    }

    void Update()
    {
        // Calculate cooldown based on attacks per second
        // If attack rate is 1, cooldown is 1s. If slowed to 0.5, cooldown is 2s.
        float fireCooldown = 1f / stats.currentAttackRate;

        // If enough time has passed, shoot!
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}