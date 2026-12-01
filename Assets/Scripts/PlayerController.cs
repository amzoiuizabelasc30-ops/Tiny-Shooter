using UnityEngine;
using UnityEngine.InputSystem; // the new Input System (as in class)

// PlayerController: moves the player with WASD, jumps with SPACE,
// turns the player to face the mouse, and kills the player if they fall off the level.
//
// Input works like in the lectures: the Player has a "Player Input" component
// (Actions = InputSystem_Actions, Behavior = Send Messages). Unity then calls
// OnMove / OnJump / OnMouseMove on this script whenever those actions happen.
//
// Movement uses a CharacterController (Unity's built-in component for walking characters).
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpHeight = 1.6f; // how high the jump goes (in Unity units / metres)
    public float gravity = -20f; // stronger than real gravity (-9.81) so jumps feel snappy

    [Header("Falling")]
    public float fallDeathY = -10f; // below this height the player dies

    CharacterController controller;
    Health health;
    Camera cam;
    float verticalVelocity; // up/down speed, changed by jumping and gravity

    // Values that arrive from the Input System messages:
    Vector2 moveInput; // WASD as a 2D vector: x = A/D, y = W/S
    bool jumpPressed; // true for one frame after SPACE is pressed
    Vector2 mouseScreenPos; // mouse position on the screen (pixels)

    void Start()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<Health>();
        cam = Camera.main; // the camera tagged "MainCamera"
    }

    // ---------- Input System messages (called by Player Input) ----------

    // Action "Move" (Vector2, bound to WASD).
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // Action "Jump" (Button, bound to SPACE).
    public void OnJump(InputValue value)
    {
        if (value.isPressed) jumpPressed = true;
    }

    // Action "MouseMove" (Value, Vector2, bound to Mouse > Position) - we add it ourselves, like in class.
    public void OnMouseMove(InputValue value)
    {
        mouseScreenPos = value.Get<Vector2>();
    }

    // ---------------------------------------------------------------------

    void Update()
    {
        Move();
        AimAtMouse();

        // Falling off a cliff = death.
        if (transform.position.y < fallDeathY)
            health.Kill();
    }

    void Move()
    {
        // 1) WASD. The camera looks down at the level, so W = forward on the map (+Z), D = right (+X).
        //    The input's Y (W/S) becomes the world's Z.
        //    normalized = moving diagonally is not faster than moving straight.
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y).normalized * moveSpeed;

        // 2) Jumping and gravity.
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f; // small push down keeps the player stuck to the ground

        // We can only jump when standing on something (no jumping in mid-air).
        if (controller.isGrounded && jumpPressed)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // physics formula: v = sqrt(2 * g * h)
        jumpPressed = false; // use the key press once, then forget it; one press = one jump

        verticalVelocity += gravity * Time.deltaTime; // gravity pulls down a bit more every frame
        move.y = verticalVelocity;

        // 3) Actually move. Time.deltaTime makes the speed the same on fast and slow computers.
        controller.Move(move * Time.deltaTime);
    }

    void AimAtMouse()
    {
        // Shoot an invisible ray from the camera through the mouse position
        Ray ray = cam.ScreenPointToRay(mouseScreenPos);

        // see where it hits a flat, invisible floor at the player's height.
        // (Same idea as in class, where we keep the hit's X and Z but use the player's own Y.)
        Plane playerPlane = new Plane(Vector3.up, transform.position);

        if (playerPlane.Raycast(ray, out float distance)) // finds where the ray crosses that floor
        {
            Vector3 mousePoint = ray.GetPoint(distance); // gives the exact 3D point under the mouse
            Vector3 lookDirection = mousePoint - transform.position; // direction FROM A TO B is B − A
            lookDirection.y = 0f; // only turn left/right, never tilt up/down

            if (lookDirection.sqrMagnitude > 0.01f) // avoid turning when the mouse is right on the player
                transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }
}