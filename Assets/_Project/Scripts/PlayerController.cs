using UnityEngine;

/// <summary>
/// Top-down 3D player controller using Rigidbody.
/// - Uses old Input Manager ("Horizontal", "Vertical").
/// - Moves on the XZ plane with WASD / arrow keys.
/// - Rotates to face the movement direction (Diablo-style).
/// - Assumes Y is locked at 1 (no jumping).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Movement speed in world units per second.")]
    public float moveSpeed = 5f;

    [Header("Rotation")]
    [Tooltip("How quickly the player rotates to face the move direction.")]
    public float rotationSpeed = 10f;

    private Rigidbody rb;
    private Vector3 inputDir;
    private Vector3 lastMoveDir = Vector3.forward;

    // Fixed Y height for the player
    private const float FixedY = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Initialize last facing direction based on current forward
        Vector3 forwardXZ = transform.forward;
        forwardXZ.y = 0f;
        if (forwardXZ.sqrMagnitude > 0.0001f)
            lastMoveDir = forwardXZ.normalized;
    }

    private void Update()
    {
        // Get raw WASD / arrow input
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        inputDir = new Vector3(h, 0f, v).normalized;

        // Remember last non-zero direction (for idle facing)
        if (inputDir.sqrMagnitude > 0.0001f)
        {
            lastMoveDir = inputDir;
        }
    }

    private void FixedUpdate()
    {
        // ----- Movement -----
        Vector3 currentPosition = rb.position;
        currentPosition.y = FixedY; // lock height

        Vector3 velocity = inputDir * moveSpeed;
        Vector3 targetPosition = currentPosition + velocity * Time.fixedDeltaTime;

        rb.MovePosition(targetPosition);

        // ----- Rotation -----
        Vector3 faceDir = lastMoveDir;
        faceDir.y = 0f;

        if (faceDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(faceDir, Vector3.up);
            Quaternion smoothedRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(smoothedRotation);
        }
    }
}
