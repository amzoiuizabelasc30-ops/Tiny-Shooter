using UnityEngine;
using UnityEngine.InputSystem; // the new Input System (as in class)

// PlayerShooting: holding the LEFT mouse button fires projectiles at a limited fire rate.
// If the mouse is over an enemy, the shot is aimed straight at it (works even if the
// enemy is on a higher/lower platform). Otherwise the shot goes straight ahead.
//
// Player Input sends its messages to EVERY script on the Player, so this script
// receives OnAttack and OnMouseMove too.
public class PlayerShooting : MonoBehaviour
{
    public GameObject projectilePrefab; // drag the PlayerProjectile prefab here
    public Transform firePoint; // empty child object in front of the player
    public float fireRate = 4f; // shots per second

    Camera cam;
    float nextFireTime; // the time (in seconds since the game started) when we may shoot again
    bool isAttacking; // true while the left mouse button is held down
    Vector2 mouseScreenPos; // mouse position on the screen (pixels)

    void Start()
    {
        cam = Camera.main;
    }

    // Action "Attack" (Button, Left Button [Mouse]).
    // With the "Press And Release" interaction we get a message on press (true) AND on release (false).
    public void OnAttack(InputValue value)
    {
        isAttacking = value.isPressed;
    }

    // Action "MouseMove" (Vector2, Mouse > Position).
    public void OnMouseMove(InputValue value)
    {
        mouseScreenPos = value.Get<Vector2>();
    }

    // the fire-rate timer
    void Update()
    {
        // Time.time = seconds since the game started.
        if (isAttacking && Time.time >= nextFireTime) // if the button is held and enough time has passed
        {
            nextFireTime = Time.time + 1f / fireRate; // "the next shot is allowed 1f / fireRate s from now"
            Shoot();
        }
    }

    // creates bullet
    void Shoot()
    {
        // Default direction: wherever the player is facing (the player already faces the mouse).
        Quaternion direction = firePoint.rotation;

        // Small aim help: if the mouse is over an enemy, aim at its centre (in 3D).
        Ray ray = cam.ScreenPointToRay(mouseScreenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, 200f, ~0, QueryTriggerInteraction.Ignore)) // "did it hit something, and what?": ray, what & where, max length, all layers, pass through trigger colliders
        {
            Health target = hit.collider.GetComponentInParent<Health>(); // If that has the tag Enemy, we aim the bullet straight at that enemy
            if (target != null && target.CompareTag("Enemy"))
                direction = Quaternion.LookRotation(target.transform.position - firePoint.position);
        }

        // Instantiate = create a copy of the prefab in the scene.
        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, direction);

        // Tell the projectile who shot it, so it does not hurt the player.
        bullet.GetComponent<Projectile>().ownerTag = gameObject.tag;
    }
}