using UnityEngine;

public class CrystalNova : MonoBehaviour
{
    [Header("Level 1 Stats")]
    public float radius = 4f; 
    public float damage = 100f;
    public float slowPercentage = 20f; 
    public float slowDuration = 4f;

    void Start()
    {
        // 1. Draw an invisible sphere at the spawn location
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);
        
        // 2. Loop through everything hit
        foreach (var hit in hitColliders)
        {
            EnemyStats enemy = hit.GetComponent<EnemyStats>();
            if (enemy != null)
            {
                // 3. Apply Damage and Slow
                enemy.TakeDamage(damage);
                enemy.ApplySlow(slowPercentage, slowDuration);
            }
        }
        
        // Destroy this VFX object after 3 seconds so it doesn't clutter your game
        Destroy(gameObject, 3f);
    }
}