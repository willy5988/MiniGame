using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 200f;
    public float jumpForce = 5f;
    public Transform legL, legR;


    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        if (legL != null && legR != null)
        {
            if (rb.velocity.magnitude > 0.1f)
            {
                float angle = Mathf.Sin(Time.time * 10f) * 30f;
                legL.localRotation = Quaternion.Euler(angle, 0, 0);
                legR.localRotation = Quaternion.Euler(-angle, 0, 0);
            }
            else
            {
                legL.localRotation = Quaternion.identity;
                legR.localRotation = Quaternion.identity;
            }
        }
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        Quaternion deltaRot = Quaternion.Euler(0, h * rotateSpeed * Time.fixedDeltaTime, 0);
        rb.MoveRotation(rb.rotation * deltaRot);

        Vector3 move = transform.forward * v * moveSpeed;
        rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}
