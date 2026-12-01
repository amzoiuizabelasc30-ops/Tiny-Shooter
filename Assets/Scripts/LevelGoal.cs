using UnityEngine;

// LevelGoal: the end of the level (behind the door).
// When the player walks into it, the GameManager loads the next level or shows the congratulations screen.
// Needs: a Collider with "Is Trigger" ticked.
public class LevelGoal : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.LevelComplete();
    }
}
