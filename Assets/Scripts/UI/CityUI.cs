using UnityEngine;

public class CityUI : MonoBehaviour
{
    public GameObject[] SectionScreens;

    [Header("Possible GameOrganiser Stuff")]
    public bool IsPlaying;
    public int PlaySpeed;


    void Start()
    {

    }
    //void Update()
    //{
    //    
    //}

    public void PlayPause()
    {
        if (IsPlaying)
        {
            IsPlaying = false;
        }
        else
        {
            IsPlaying = true;
        }
    }

    public void PlaySpeedincrease()
    {
        if (PlaySpeed >= 3)
        {
            PlaySpeed = 1;
        }
        else
        {
            PlaySpeed++;
        }

        Debug.Log(PlaySpeed);
    }
    public void OpenSectionScreen(int ScreenClicked)
    {

    }

    public void EconamyInstansing(int ScreenClicked)
    {

    }
}
