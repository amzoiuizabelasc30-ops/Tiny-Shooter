using UnityEngine;

// Health: HP for anything that can be damaged. Used by the player AND the enemies.
// - Player (tag "Player") at 0 HP -> tells the GameManager, which restarts the level.
// - Enemy  (tag "Enemy")  at 0 HP -> the enemy is destroyed.
public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    // Optional: a particle effect prefab (e.g. an explosion) created when this dies. Leave empty for none.
    public GameObject deathEffectPrefab;

    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    void Awake()
    {
        CurrentHealth = maxHealth; // start full
    }

    // Called by Projectile.cs when a bullet hits us.
    public void TakeDamage(int amount)
    {
        if (IsDead) return; // already dead, ignore extra hits

        // Mathf.Max stops HP from going below 0 (so the UI never shows -10).
        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);

        if (CurrentHealth == 0)
            Die();
    }

    // Instant death, used when the player falls off a cliff.
    public void Kill()
    {
        TakeDamage(CurrentHealth);
    }

    void Die()
    {
        // Spawn the particle effect where we died (Quaternion.identity = no rotation), like in class.
        if (deathEffectPrefab != null)
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);

        if (CompareTag("Player"))
        {
            GameManager.Instance.PlayerDied();
            gameObject.SetActive(false); // hide the player; the level restarts after a short delay
        }
        else
        {
            Destroy(gameObject); // enemies simply disappear
        }
    }
}