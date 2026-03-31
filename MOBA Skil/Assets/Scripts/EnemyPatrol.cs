using UnityEngine;

[RequireComponent(typeof(EnemyStats))]
public class EnemyPatrol : MonoBehaviour
{
    public float patrolDistance = 5f;
    private Vector3 startPosition;
    private EnemyStats stats;
    private float journey = 0f;

    void Start()
    {
        startPosition = transform.position;
        stats = GetComponent<EnemyStats>();
    }

    void Update()
    {
        // Journey increases based on the current movement speed
        journey += stats.currentMoveSpeed * Time.deltaTime;
        
        // PingPong bounces the value back and forth between 0 and patrolDistance
        float pingPong = Mathf.PingPong(journey, patrolDistance);
        
        // Apply the movement on the X axis
        transform.position = startPosition + new Vector3(pingPong, 0, 0);
    }
}