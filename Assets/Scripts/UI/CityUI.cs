using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CityUI : MonoBehaviour
{
    public GameObject[] SectionScreens;
    public GameObject[] EconomyScreens;
    public GameObject SelectionInstPoint;
    public GameObject EconomyInstPoint;
    public GameObject MainMenu;

    [Header("Screens")]
    public bool PrimaryMenuOpen;
    public bool InfoScreenOpen;
    public bool SubScreenOpen;

    [Header("Building")]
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
    public void InputEsc(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (SubScreenOpen)
            {
                if (InfoScreenOpen)
                {
                    InfoScreenOpen = false;
                }
                else
                {
                    SubScreenOpen = false;
                }
            }
            else if (InfoScreenOpen)
            {
                InfoScreenOpen = false;
            }
            else
            {

            }
        }
    }


    public void OpenSectionScreen(int ScreenClicked)
    {
        if(SelectionInstPoint.transform.childCount > 0)
        {
            Destroy(SelectionInstPoint.transform.GetChild(0).gameObject);
        }

        var GO = Instantiate(SectionScreens[ScreenClicked], SelectionInstPoint.transform);
        GO.GetComponent<Selectorextender>().CityUI = this.GetComponent<CityUI>();
    }
    public void EconamyInstansing(int ScreenClicked)
    {

        if (EconomyInstPoint.transform.childCount > 0)
        {
            Destroy(EconomyInstPoint.transform.GetChild(0).gameObject);
        }

        Instantiate(EconomyScreens[ScreenClicked], EconomyInstPoint.transform);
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
