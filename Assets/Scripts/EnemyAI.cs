using UnityEngine;
using UnityEngine.AI; // needed for NavMeshAgent

// EnemyAI: simple behaviour with 3 states, checked every frame:
//   1. IDLE   - the player is far away (outside detectionRange): stand still.
//   2. CHASE  - the player is close: walk towards them using the NavMesh
//               (the NavMeshAgent finds a path around walls and up ramps/platforms).
//   3. ATTACK - the player is within attackRange AND visible: stop, turn to them, shoot.
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    [Header("Behaviour")]
    public float detectionRange = 15f; // starts chasing inside this distance
    public float attackRange = 8f;     // starts shooting inside this distance

    [Header("Shooting")]
    public GameObject projectilePrefab; // drag the EnemyProjectile prefab here
    public Transform firePoint;         // empty child in front of the enemy
    public float fireRate = 1f;         // shots per second

    NavMeshAgent agent;
    Transform player;
    float nextFireTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Find the player by its tag. Works for enemies placed in the level AND spawned ones.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    void Update()
    {
        // Safety check: the agent only works if it is standing on the baked NavMesh.
        if (!agent.isOnNavMesh) return;

        // No player, or the player is dead (hidden) -> do nothing.
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            agent.isStopped = true;
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > detectionRange)
        {
            // IDLE
            agent.isStopped = true;
        }
        else if (distance <= attackRange && CanSeePlayer())
        {
            // ATTACK: stand still, face the player, shoot.
            agent.isStopped = true;
            FacePlayer();
            if (Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + 1f / fireRate;
                Shoot();
            }
        }
        else
        {
            // CHASE: SetDestination makes the agent calculate a path on the NavMesh and walk it.
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
    }

    // Raycast = invisible laser. If the first thing it hits is the player, there is no wall in between.
    bool CanSeePlayer()
    {
        Vector3 direction = player.position - firePoint.position;
        if (Physics.Raycast(firePoint.position, direction, out RaycastHit hit, attackRange + 2f,
                            ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.collider.CompareTag("Player");
        }
        return false;
    }

    void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f; // only rotate left/right
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    void Shoot()
    {
        // Aim straight at the player (in 3D, so it also works if the player is higher or lower).
        Quaternion aim = Quaternion.LookRotation(player.position - firePoint.position);
        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, aim);
        bullet.GetComponent<Projectile>().ownerTag = gameObject.tag; // "Enemy"
    }

    // Draws the two ranges in the Scene view when the enemy is selected (just a visual helper).
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
