using UnityEngine;

// CameraFollow: top-down (aerial) camera that follows the player smoothly.
// Put this on the Main Camera. The camera is NOT a child of the player,
// so it does not spin when the player turns towards the mouse.
public class CameraFollow : MonoBehaviour
{
    public Transform target;                             // the player
    public Vector3 offset = new Vector3(0f, 16f, -7f);   // high above and a bit behind
    public float smoothSpeed = 8f;

    void Start()
    {
        // Jump straight to the right spot and look at the player once.
        // Because the offset never changes, the camera angle never needs to change either.
        transform.position = target.position + offset;
        transform.LookAt(target);
    }

    // LateUpdate: move the camera after the player has moved this frame (avoids jitter).
    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset;
        // Lerp = move part of the way there each frame -> smooth following.
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
