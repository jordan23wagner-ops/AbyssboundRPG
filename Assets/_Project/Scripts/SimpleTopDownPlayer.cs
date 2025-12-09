using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleTopDownPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody rb;
    private Vector3 inputDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Hard-set the important bits so the Inspector can’t mess us up
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        inputDir = new Vector3(h, 0f, v).normalized;
    }

    void FixedUpdate()
    {
        // Simple velocity-based movement
        if (inputDir.sqrMagnitude > 0f)
        {
            rb.linearVelocity = inputDir * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}
