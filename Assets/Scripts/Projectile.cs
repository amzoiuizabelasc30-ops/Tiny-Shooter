using UnityEngine;

// Projectile: used by BOTH the player's and the enemies' bullets (two prefabs, same script,
// different speed/damage/colour). It flies forward, damages whatever it hits that has Health,
// and destroys itself when it hits something or after a few seconds.
// Needs: a Collider with "Is Trigger" ticked + a Rigidbody with "Is Kinematic" ticked.
public class Projectile : MonoBehaviour
{
    public float speed = 20f;
    public int damage = 10;
    public float lifetime = 3f; // seconds before it disappears on its own

    // Set by whoever fires it ("Player" or "Enemy"). HideInInspector = not shown in the Inspector.
    [HideInInspector] public string ownerTag;

    void Start()
    {
        // Destroy(object, delay): removes the bullet after "lifetime" seconds
        // so missed shots don't stay in the scene forever (extra point!).
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Move forward (the blue Z arrow of the object) every frame.
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    // Called by Unity when this trigger collider touches another collider.
    void OnTriggerEnter(Collider other)
    {
        // Ignore other triggers: coins, the switch, the goal, other bullets.
        if (other.isTrigger) return;

        // GetComponentInParent also checks the parent objects, in case we hit a child part.
        Health health = other.GetComponentInParent<Health>();
        if (health != null)
        {
            // No friendly fire: player bullets ignore the player, enemy bullets ignore enemies.
            if (health.CompareTag(ownerTag)) return;

            health.TakeDamage(damage);
        }

        // We hit something solid (a character, a wall, the floor) -> the bullet is gone (extra point!).
        Destroy(gameObject);
    }
}
