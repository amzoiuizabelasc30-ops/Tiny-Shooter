using UnityEngine;

// Coin: spins in place. When the player touches it, it adds 1 coin and disappears.
// Needs: a Collider with "Is Trigger" ticked.
public class Coin : MonoBehaviour
{
    public float rotateSpeed = 90f; // degrees per second

    void Update()
    {
        // Spin around the world's up axis (purely visual).
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddCoin();
            Destroy(gameObject);
        }
    }
}
