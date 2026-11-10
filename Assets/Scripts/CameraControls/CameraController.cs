using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public Rigidbody rb;

    public float MoveSpeed;
    public float ScrollSpeed;

    public Vector2 m_moveAmt;
    public bool MajorMenuOpen = false;


    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!MajorMenuOpen)
        {
            Walking();
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        m_moveAmt = context.ReadValue<Vector2>();
    }

    public void Walking()
    {
        //rb.AddRelativeForce(this.GetComponent<Collider>().transform.forward + new Vector3(rb.position.x + (m_moveAmt.x * MoveSpeed), rb.position.y, rb.position.z + (-m_moveAmt.y * MoveSpeed)));

        rb.position = new Vector3(rb.position.x + (m_moveAmt.x * MoveSpeed), rb.position.y, rb.position.z + (-m_moveAmt.y * MoveSpeed));
    }
}
