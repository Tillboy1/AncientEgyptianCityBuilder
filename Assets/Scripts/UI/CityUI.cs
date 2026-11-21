using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;
using TMPro;

public class CityUI : MonoBehaviour
{
    [Header("instanceScreens")]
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
    public Vector3 LastPhantomPos;
    public int PhantomRotation;

    public int totalBuildingIds;
    public int phantomID;

    public Material PhantomMatPos;
    public Material PhantomMatNeg;
    public GameObject PhantomObj = null;

    public LayerMask GroundMask;
    public GameObject Ground;

    public bool BuildingActive = false;
    public bool BulldozingActive = false;
    public bool Interact = false;

    public CityManager CityManager;
    [Header("Possible GameOrganiser Stuff")]
    public bool IsPlaying;
    public int PlaySpeed = 1;

    [Header("City info")]
    public Slider HousingDemandSlide;
    public Slider ShopsDemandSlide;
    public Slider IndustryDemandSlide;

    public TMP_Text TimeText;
    public TMP_Text CurrentTimeText;
    public TMP_Text CityName;
    public TMP_Text MilestoneText;

    public TMP_Text Populationtext;
    public TMP_Text Moneytext;

    public GameObject[] HappyMeter;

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

        UpdateScreenUI();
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
    public void Rotate(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if (PhantomHolder.transform.childCount > 0)
            {
                PhantomRotation += 45;
                PhantomHolder.transform.GetChild(0).transform.rotation = Quaternion.Euler(-90, PhantomRotation, PhantomHolder.transform.GetChild(0).transform.rotation.z);
            }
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
    #region Building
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
        //Debug.Log(hit.collider.gameObject.name + "was hit");
        //Debug.DrawLine(CameraRay.origin, hit.point, Color.red, 5f);

        if(PhantomObj != null)
        {
            if (PhantomObj.GetComponent<PhantomScript>().BuildIsClear)
            {
                if (SelectedBuilding != null)
                {
                    Instantiate(SelectedBuilding, LastPhantomPos, Quaternion.Euler(-90, PhantomRotation, 0), WorldObj.transform);
                }
                else
                {
                    Debug.Log("no selected building despite in buildmode");
                }
            }
            else
            {
                Debug.Log("Not Clear");
            }
        }
        

        if(PhantomHolder.transform.childCount != 0)
        {
            Destroy(PhantomHolder.transform.GetChild(0).gameObject);
        }

        Interact = false; BuildingActive = false;
    }
    public void PhantomBuild()
    {
        PhantomScript OPS = null;
        Rigidbody Rb = null;

        Ray CameraRay = Camera.main.ScreenPointToRay(MousePos);

        if (Physics.Raycast(CameraRay, out RaycastHit hit, 1000, GroundMask))
        {
            if (PhantomHolder.transform.childCount == 0)
            {
                PhantomObj = Instantiate(SelectedBuilding, hit.point, Quaternion.Euler(-90, 0, 0), PhantomHolder.transform); // Quaternion.identity
                totalBuildingIds++;
                PhantomObj.GetComponent<BaseBuilding>().BuildingID = totalBuildingIds;
                phantomID = totalBuildingIds;

                PhantomObj.GetComponent<BaseBuilding>().enabled = false;
                OPS = PhantomObj.AddComponent<PhantomScript>();
                Rb = PhantomObj.AddComponent<Rigidbody>();

                OPS.Ground = Ground;
                OPS.PhantomMatPos = PhantomMatPos;
                OPS.PhantomMatNeg = PhantomMatNeg;

                Rb.useGravity = false;
                Rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
            }
            else if (PhantomHolder.transform.GetChild(0).GetComponent<BaseBuilding>().BuildingID != phantomID)
            {
                Destroy(PhantomHolder.transform.GetChild(0).gameObject);

                PhantomObj = Instantiate(SelectedBuilding, hit.point, Quaternion.Euler(-90,0,0), PhantomHolder.transform);
            }
            LastPhantomPos = PhantomHolder.transform.GetChild(0).gameObject.transform.position = new Vector3(hit.point.x, hit.point.y, hit.point.z);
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
    #endregion
    #region
    public void UpdateScreenUI()
    {
        HousingDemandSlide.value = CityManager.DemandForHouses;
        ShopsDemandSlide.value = CityManager.DemandForStores;
        IndustryDemandSlide.value = CityManager.DemandForIndustry;

        if (CityManager.IsPlaying)
        {
            TimeText.text = "x" + CityManager.PlaySpeed;
        }
        else
        {
            TimeText.text = "||";
        }

        MilestoneText.text = CityManager.MilestoneName;
        CityName.text = CityManager.CityName;

        Populationtext.text = CityManager.Population.ToString();
        Moneytext.text = CityManager.Money.ToString();

        #region Happyness Scale
        foreach (GameObject item in HappyMeter)
        {
            item.GetComponent<Image>().color = new Color(0.990566f, 0.6318622f, 0.2382965f);
        }
        if (CityManager.MaxHappiness != 0)
        {
            if (CityManager.MaxHappiness / CityManager.Happiness < 20)
            {
                HappyMeter[0].GetComponent<Image>().color = new Color(0, 1, 0);
            }
            else if (CityManager.MaxHappiness / CityManager.Happiness >= 20 && CityManager.MaxHappiness / CityManager.Happiness < 40)
            {
                HappyMeter[0].GetComponent<Image>().color = new Color(0, 1, 0);
            }
            else if (CityManager.MaxHappiness / CityManager.Happiness >= 40 && CityManager.MaxHappiness / CityManager.Happiness < 60)
            {
                HappyMeter[0].GetComponent<Image>().color = new Color(0, 1, 0);
            }
            else if (CityManager.MaxHappiness / CityManager.Happiness >= 60 && CityManager.MaxHappiness / CityManager.Happiness < 80)
            {
                HappyMeter[0].GetComponent<Image>().color = new Color(0, 1, 0);
            }
            else if (CityManager.MaxHappiness / CityManager.Happiness >= 80)
            {
                HappyMeter[0].GetComponent<Image>().color = new Color(0, 1, 0);
            }
        }
        #endregion
        #region Time
        int Hours = Mathf.FloorToInt(CityManager.CurrentTimeOfDay / 60);
        int minutes = Mathf.FloorToInt(CityManager.CurrentTimeOfDay % 60);
        CurrentTimeText.text = string.Format("{0:00}:{1:00}", Hours, minutes);
        #endregion
    }

    #endregion
}
