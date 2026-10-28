using UnityEngine;
using UnityEngine.InputSystem;

public class CityUI : MonoBehaviour
{
    public GameObject[] SectionScreens;
    public GameObject[] EconomyScreens;
    public GameObject SelectionInstPoint;
    public GameObject EconomyInstPoint;

    public GameObject SelectedBuilding;
    public bool BuildingActive;
    public bool Interact;

    public CityManager CityManager;
    [Header("Possible GameOrganiser Stuff")]
    public bool IsPlaying;
    public int PlaySpeed = 1;


    void Start()
    {

    }
    void Update()
    {
        if (Interact && BuildingActive)
        {
            BuildingMode();
        }
    }

    public void InputInteract(InputAction.CallbackContext context)
    {
        Interact = true;
    }


    public void OpenSectionScreen(int ScreenClicked)
    {

    }

    public void EconamyInstansing(int ScreenClicked)
    {

    }
    public void BuildingSelection(GameObject GO)
    {
        BuildingActive = true;
        SelectedBuilding = GO;
    }

    public void ActionInteract()
    {
        Interact = false;
    }
    public void BuildingMode()
    {
        Interact = false; BuildingActive = false;
    }
}
