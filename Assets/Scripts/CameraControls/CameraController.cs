using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public Rigidbody rb;

    public float MoveSpeed;
    public float ScrollSpeed = 5;

    public float DesiredHight = 12;
    public int MaxScroll = 12;
    public int MinScroll = 50;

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
            if (rb.position.y != DesiredHight)
            {
                ChangingHight();
            }
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        m_moveAmt = context.ReadValue<Vector2>();
    }
    public void Scroll(InputAction.CallbackContext context)
    {

        if (DesiredHight + context.ReadValue<float>() >= MaxScroll && (DesiredHight + context.ReadValue<float>() <= MinScroll))
        {
            DesiredHight += context.ReadValue<float>();
        }
    }

    public void Walking()
    {
        //rb.AddRelativeForce(this.GetComponent<Collider>().transform.forward + new Vector3(rb.position.x + (m_moveAmt.x * MoveSpeed), rb.position.y, rb.position.z + (-m_moveAmt.y * MoveSpeed)));

        rb.position = new Vector3(rb.position.x + (m_moveAmt.x * MoveSpeed), rb.position.y, rb.position.z + (m_moveAmt.y * MoveSpeed));
    }
    public void ChangingHight()
    {
        if (rb.position.y < DesiredHight)
        {
            rb.position = new Vector3(rb.position.x, rb.position.y + (ScrollSpeed * Time.deltaTime), rb.position.z);
            rb.position.Normalize();
        }
        else
        {
            rb.position = new Vector3(rb.position.x, rb.position.y + (-ScrollSpeed * Time.deltaTime), rb.position.z);
            rb.position.Normalize();
        }

        if(DesiredHight - rb.position.y < 0.2f)
        {
            //Debug.Log(DesiredHight + "-" + rb.position.y + "<" + 0.2f);
            rb.position = new Vector3(rb.position.x, DesiredHight, rb.position.z);
        }
        else if (rb.position.y - DesiredHight < 0.2f)
        {
            //Debug.Log(rb.position.y + "-" + DesiredHight + "<" + 0.2f);
            rb.position = new Vector3(rb.position.x, DesiredHight, rb.position.z);
        }

        //if (rb.position.y > MaxScroll)
        //{
        //    rb.position = new Vector3(rb.position.x, MaxScroll, rb.position.z);
        //}
        //if (rb.position.y < MinScroll)
        //{
        //    rb.position = new Vector3(rb.position.x, MinScroll, rb.position.z);
        //}
    }
}
