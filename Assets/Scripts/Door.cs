using UnityEngine;

// Door: blocks the way to the goal. When Open() is called (by ExitSwitch),
// it slides smoothly (up, by default) until it is out of the way.
public class Door : MonoBehaviour
{
    public Vector3 openOffset = new Vector3(0f, 4f, 0f); // how far it moves when opening
    public float openSpeed = 2f;                         // units per second

    Vector3 openPosition;
    bool isOpen;

    void Start()
    {
        openPosition = transform.position + openOffset;
    }

    public void Open()
    {
        isOpen = true;
    }

    void Update()
    {
        if (isOpen)
        {
            // MoveTowards moves a little bit closer every frame and stops exactly at the target.
            transform.position = Vector3.MoveTowards(transform.position, openPosition, openSpeed * Time.deltaTime);
        }
    }
}
