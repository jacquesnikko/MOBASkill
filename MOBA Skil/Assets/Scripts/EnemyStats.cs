using System.Collections;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float health = 500f;
    
    [Header("Movement")]
    public float baseMoveSpeed = 5f;
    public float currentMoveSpeed;

    [Header("Attack (Attacks per second)")]
    public float baseAttackRate = 1f; // 1 attack per second
    public float currentAttackRate;

    void Start()
    {
        currentMoveSpeed = baseMoveSpeed;
        currentAttackRate = baseAttackRate;
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage! Health: {health}");
        
        if (health <= 0) 
        {
            Destroy(gameObject);
        }
    }

    public void ApplySlow(float slowPercentage, float duration)
    {
        StartCoroutine(SlowRoutine(slowPercentage, duration));
    }

    private IEnumerator SlowRoutine(float slowPercentage, float duration)
    {
        // Calculate the multiplier (e.g., 20% slow = 0.8 multiplier)
        float slowMultiplier = 1f - (slowPercentage / 100f);
        
        // Apply the slow to BOTH movement and attack speed
        currentMoveSpeed = baseMoveSpeed * slowMultiplier;
        currentAttackRate = baseAttackRate * slowMultiplier;
        
        // Wait for the duration of the slow
        yield return new WaitForSeconds(duration);
        
        // Return to normal
        currentMoveSpeed = baseMoveSpeed;
        currentAttackRate = baseAttackRate;
    }
}