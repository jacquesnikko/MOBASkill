using System.Collections;
using UnityEngine;
using UnityEngine.AI; // Required for click-to-move!

[RequireComponent(typeof(NavMeshAgent))]
public class CM_Controller : MonoBehaviour
{
    [Header("Movement")]
    public LayerMask groundLayer;
    private NavMeshAgent agent;

    [Header("Crystal Nova")]
    public GameObject novaVfxPrefab;
    public GameObject novaIndicatorPrefab; // The see-through decal we just made
    private GameObject activeIndicator;
    private bool isTargetingNova = false;

    [Header("Freezing Field (Ultimate)")]
    public GameObject freezingFieldVfxPrefab;
    public float ultRadius = 6.85f; 
    public float ultDamagePerTick = 20f; 
    public float ultSlowPercentage = 30f;
    public float ultTickRate = 0.1f;
    public float ultMaxDuration = 10f;
    
    private bool isChanneling = false;
    private GameObject activeUltVfx;

    void Start()
    {
        // Grab the NavMeshAgent component automatically
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // --- 1. DOTA MOVEMENT & CANCELING ---
        if (Input.GetMouseButtonDown(1)) // Right-Click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
            {
                // If we right-click to move while channeling, cancel the ultimate!
                if (isChanneling)
                {
                    StopUltimate();
                }

                // If we are aiming Q and right-click, cancel the aim mode!
                if (isTargetingNova)
                {
                    CancelTargeting();
                }

                // Tell the player to walk to the clicked point
                agent.SetDestination(hit.point);
            }
        }

        // If we are currently channeling, lock out other abilities
        if (isChanneling) return;

        // --- 2. CRYSTAL NOVA AIMING & CASTING ---
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!isTargetingNova)
            {
                // Enter targeting mode and spawn the indicator
                isTargetingNova = true;
                activeIndicator = Instantiate(novaIndicatorPrefab);
            }
            else
            {
                // Press Q again to cancel targeting
                CancelTargeting();
            }
        }

        // If we are in targeting mode, make the indicator follow the mouse
        if (isTargetingNova && activeIndicator != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
            {
                activeIndicator.transform.position = hit.point;

                // Left-Click to Cast
                if (Input.GetMouseButtonDown(0)) 
                {
                    // Stop the player from moving when they cast
                    agent.SetDestination(transform.position); 

                    // Spawn the damage VFX and end targeting mode
                    Instantiate(novaVfxPrefab, hit.point, Quaternion.identity);
                    CancelTargeting();
                }
            }
        }

        // --- 3. FREEZING FIELD (Ultimate) ---
        if (Input.GetKeyDown(KeyCode.R) && !isTargetingNova)
        {
            // Stop movement before we start channeling
            agent.SetDestination(transform.position);
            StartCoroutine(ChannelFreezingField());
        }
    }

    void CancelTargeting()
    {
        isTargetingNova = false;
        if (activeIndicator != null)
        {
            Destroy(activeIndicator);
        }
    }

    IEnumerator ChannelFreezingField()
    {
        isChanneling = true;
        float timer = 0f;
        
        activeUltVfx = Instantiate(freezingFieldVfxPrefab, transform.position, Quaternion.identity, transform);

        while (timer < ultMaxDuration && isChanneling)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, ultRadius);
            foreach (var hit in hitColliders)
            {
                EnemyStats enemy = hit.GetComponent<EnemyStats>();
                if (enemy != null)
                {
                    enemy.TakeDamage(ultDamagePerTick);
                    enemy.ApplySlow(ultSlowPercentage, 0.5f); 
                }
            }
            
            timer += ultTickRate;
            yield return new WaitForSeconds(ultTickRate);
        }

        StopUltimate();
    }

    void StopUltimate()
    {
        isChanneling = false;
        if (activeUltVfx != null)
        {
            Destroy(activeUltVfx);
        }
    }
}