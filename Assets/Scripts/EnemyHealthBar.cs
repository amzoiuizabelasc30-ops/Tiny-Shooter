using UnityEngine;
using UnityEngine.UI;

// EnemyHealthBar: a small HP bar floating above each enemy.
// Put this on a World Space Canvas that is a CHILD of the enemy prefab.
// The bar always turns to face the camera so it is readable from above.
public class EnemyHealthBar : MonoBehaviour
{
    public Health health; // the enemy's Health (on the parent object)
    public Slider slider;

    Camera cam;

    void Start()
    {
        cam = Camera.main;
        slider.maxValue = health.maxHealth;
    }

    // LateUpdate runs after all Update() calls, so the enemy has already moved/rotated this frame.
    void LateUpdate()
    {
        slider.value = health.CurrentHealth;

        // Copy the camera's rotation -> the bar is always flat towards the screen,
        // even when the enemy turns around.
        transform.rotation = cam.transform.rotation;
    }
}
