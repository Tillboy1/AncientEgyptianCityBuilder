using Unity.VisualScripting;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.InputSystem;

public class CityUI : MonoBehaviour
{
    public GameObject[] SectionScreens;
    public GameObject[] EconomyScreens;
    public GameObject SelectionInstPoint;
    public GameObject EconomyInstPoint;

    [Header("Screens")]
    public bool PrimaryMenuOpen;
    public bool InfoScreenOpen;
    public bool SubScreenOpen;

    public GameObject PrimaryMenu;
    public GameObject infoButton;
    public GameObject InfoScreen;
    public GameObject SubScreen;

    [Header("Building")]
    public GameObject SelectedBuilding;
    public GameObject WorldObj;
    public GameObject PhantomHolder;

    public Material PhantomMatPos;
    public Material PhantomMatNeg;
    public LayerMask GroundMask;
    public GameObject Ground;

    public bool BuildingActive = false;
    public bool BulldozingActive = false;
    public bool Interact = false;

    public CityManager CityManager;
    [Header("Possible GameOrganiser Stuff")]
    public bool IsPlaying;
    public int PlaySpeed = 1;


    [Header("Mouse")]
    public Vector2 MousePos;

    void Start()
    {

    }
    void Update()
    {
        if (Interact && BuildingActive)
        {
            BuildingMode();
        }
        else if (Interact && BulldozingActive)
        {
            BulldozingMode();
        }

        if (!Interact && BuildingActive)
        {
            PhantomBuild();
        }
    }

    #region Inputs

    public void MouseMovement(InputAction.CallbackContext context)
    {
        MousePos = context.ReadValue<Vector2>();
    }
    public void InputInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("LeftClicked");

            Interact = true;
        }
    }
    public void Escape(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (BulldozingActive)
            {
                BulldozingActive = false;
            }
            else if (SubScreenOpen)
            {
                Debug.Log(1);
                if (InfoScreenOpen)
                {
                    infoButton.SetActive(true);
                    InfoScreen.SetActive(false);
                    InfoScreenOpen = false;
                }
                else
                {
                    SubScreen.SetActive(false);
                    SubScreenOpen = false;
                }
            }
            else if (InfoScreenOpen)
            {
                Debug.Log(2);
                infoButton.SetActive(true);
                InfoScreen.SetActive(false);
                InfoScreenOpen = false;
            }
            else if (PrimaryMenuOpen)
            {
                Debug.Log(3);
                PrimaryMenu.gameObject.SetActive(false);
                PrimaryMenuOpen = false;
            }
            else
            {
                Debug.Log(4);
                PrimaryMenu.gameObject.SetActive(true);
                PrimaryMenuOpen = true;
            }
        }
    }

    public void Bulldoze(InputAction.CallbackContext context)
    {
        if (BulldozingActive)
        {
            BulldozingActive = false;
        }
        else
        {
            BulldozingActive = true;
        }
    }

    public void InfoBtn()
    {
        InfoScreen.SetActive(true);
        infoButton.SetActive(false);
        InfoScreenOpen = true;
    }
    public void ClosePrimaryMenu()
    {
        PrimaryMenu.gameObject.SetActive(false);
        PrimaryMenuOpen = false;
    }
    #endregion
    #region instanciating
    public void OpenSectionScreen(int ScreenClicked)
    {
        if (SelectionInstPoint.transform.childCount > 0)
        {
            Destroy(SelectionInstPoint.transform.GetChild(0).gameObject);
        }

        var GO = Instantiate(SectionScreens[ScreenClicked], SelectionInstPoint.transform);
        GO.GetComponent<Selectorextender>().CityUI = this.GetComponent<CityUI>();
        SubScreen = GO;
        SubScreenOpen = true;
    }
    public void EconamyInstansing(int ScreenClicked)
    {

        if (EconomyInstPoint.transform.childCount > 0)
        {
            Destroy(EconomyInstPoint.transform.GetChild(0).gameObject);
        }

        Instantiate(EconomyScreens[ScreenClicked], EconomyInstPoint.transform);
    }
    #endregion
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

        Ray CameraRay = Camera.main.ScreenPointToRay(MousePos);

        if (Physics.Raycast(CameraRay, out RaycastHit hit))
        {
            //Debug.Log(hit.collider.gameObject.name + "was hit");
            //Debug.DrawLine(CameraRay.origin, hit.point, Color.red, 5f);

            if (SelectedBuilding != null)
            {
                var OBJ = Instantiate(SelectedBuilding, hit.point, Quaternion.Euler(-90, 0, 0), WorldObj.transform);
            }
            else
            {
                Debug.Log("no selected building despite in buildmode");
            }
        }

        if(PhantomHolder.transform.childCount != 0)
        {
            Destroy(PhantomHolder.transform.GetChild(0));
        }

        Interact = false; BuildingActive = false;
    }
    public void PhantomBuild()
    {
        Ray CameraRay = Camera.main.ScreenPointToRay(MousePos);
        GameObject Obj = null;

        if (Physics.Raycast(CameraRay, out RaycastHit hit, 1000, GroundMask))
        {
            if (PhantomHolder.transform.childCount == 0)
            {
                Obj = Instantiate(SelectedBuilding, hit.point, Quaternion.Euler(-90, 0, 0), PhantomHolder.transform); // Quaternion.identity
            }
            else if (PhantomHolder.transform.GetChild(0).gameObject != SelectedBuilding)
            {
                Destroy(PhantomHolder.transform.GetChild(0).gameObject);

                Obj = Instantiate(SelectedBuilding, hit.point, Quaternion.Euler(-90,0,0), PhantomHolder.transform);
            }
            
            Obj.GetComponent<BaseBuilding>().enabled = false;
            PhantomScript OPS = Obj.AddComponent<PhantomScript>();
            OPS.Ground = Ground;

            if (OPS.BuildIsClear)
            {
                Obj.GetComponent<Renderer>().material = PhantomMatPos;
            }
            else
            {
                Obj.GetComponent<Renderer>().material = PhantomMatNeg;
            }

                PhantomHolder.transform.GetChild(0).gameObject.transform.position = new Vector3(hit.point.x, hit.point.y, hit.point.z);
        }
    }
    public void BulldozingMode()
    {
        Ray CameraRay = Camera.main.ScreenPointToRay(MousePos);

        if (Physics.Raycast(CameraRay, out RaycastHit hit))
        {
            //Debug.Log(hit.collider.gameObject.name + "was hit");
            //Debug.DrawLine(CameraRay.origin, hit.point, Color.red, 5f);

            if (hit.collider.GetComponent<BaseBuilding>())
            {
                Destroy(hit.collider.gameObject);
            }
        }

        Interact = false;
    }
}
