using System.Collections.Generic;
using UnityEngine;

public class PhantomScript : MonoBehaviour
{
    public bool BuildIsClear = true;
    public GameObject Ground;

    public List<GameObject> ObjectsInWay = new List<GameObject>();
    public Material PhantomMatPos;
    public Material PhantomMatNeg;

    public void Start()
    {
        Debug.Log("start");
        CheckClear();
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision != null)
        {
            if (collision.gameObject != Ground)
            {
                Debug.Log(collision.gameObject.name + " is the way");

                ObjectsInWay.Add(collision.gameObject);
                BuildIsClear = false;

                CheckClear();
            }
        }
    }
    public void OnCollisionExit(Collision collision)
    {
        ObjectsInWay.Remove(collision.gameObject);

        if(ObjectsInWay.Count <= 0)
        {
            Debug.Log("Build is clear");
            BuildIsClear = true;
        }
        CheckClear();
    }

    public void CheckClear()
    {
        Debug.Log("Check");

        if (BuildIsClear)
        {
            GetComponent<Renderer>().material = PhantomMatPos;
            Debug.Log("Pos");
        }
        else
        {
            GetComponent<Renderer>().material = PhantomMatNeg;
            Debug.Log("Neg");
        }
    }
}
