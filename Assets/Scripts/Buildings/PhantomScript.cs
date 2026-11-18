using UnityEngine;

public class PhantomScript : MonoBehaviour
{
    public bool BuildIsClear = true;
    public GameObject Ground;

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject != Ground)
        {
            BuildIsClear = false;
        }
    }
}
