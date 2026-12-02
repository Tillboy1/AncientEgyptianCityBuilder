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

    [Header("ToolTip")]
    public GameObject ToolTipIns;
    public int ActiveTipScreen;
    public Vector2 Ofset;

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
        ToolTip();

        if (ToolTipIns.activeSelf)
        {
            ActiveTooltip();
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
            Interact = true;
        }
    }
    public void RightClick(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (BuildingActive)
            {
                SelectedBuilding = null;
                BuildingActive = false;
                Interact = false;

                if (PhantomHolder.transform.childCount > 0)
                {
                    Destroy(PhantomHolder.transform.GetChild(0).gameObject);
                }
            }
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
                infoButton.SetActive(true);
                InfoScreen.SetActive(false);
                InfoScreenOpen = false;
            }
            else if (PrimaryMenuOpen)
            {
                PrimaryMenu.gameObject.SetActive(false);
                PrimaryMenuOpen = false;
            }
            else
            {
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
                    if (CityManager.Money >= SelectedBuilding.GetComponent<BaseBuilding>().CostToBuild)
                    {
                        CityManager.Money -= SelectedBuilding.GetComponent<BaseBuilding>().CostToBuild;

                        GameObject BuildHolder = Instantiate(SelectedBuilding, LastPhantomPos, Quaternion.Euler(-90, PhantomRotation, 0), WorldObj.transform);
                        BuildHolder.GetComponent<BaseBuilding>().Manager = CityManager;

                        if (BuildHolder.GetComponent<HouseLocaton>())
                        {
                            CityManager.HousesAvalable++;
                            CityManager.HouseLocatons.Add(BuildHolder.GetComponent<HouseLocaton>());

                            HouseLocaton HouseInfo = BuildHolder.GetComponent<HouseLocaton>();

                            int popmaxincrease = Random.Range(6, 12);
                            HouseInfo.PeopleMax = popmaxincrease;
                            CityManager.MaxPopulation = CityManager.MaxPopulation + popmaxincrease;
                        }
                        else if (BuildHolder.GetComponent<ProfitableLocation>())
                        {
                            CityManager.profitableLocations.Add(BuildHolder.GetComponent<ProfitableLocation>());

                            if (BuildHolder.GetComponent<ShopLocation>())
                            {
                                ShopLocation SHB = BuildHolder.GetComponent<ShopLocation>();
                                int Randomnum = Random.Range(0, 5);

                                switch (Randomnum)
                                {
                                    case 0:
                                        SHB.GoodsToSell = Shoptype.Food;
                                        SHB.GoodsSellPricemin = 4;
                                        SHB.GoodsSellPriceMax = 7;
                                        SHB.GoodsSoldPerHour = 8;

                                        SHB.PeopleNeedded = 7;
                                        SHB.WageperWorker = 1;
                                        SHB.ChanceOfDeath = 0;
                                        break;
                                    case 1:
                                        SHB.GoodsToSell = Shoptype.Clothes;
                                        SHB.GoodsSellPricemin = 5;
                                        SHB.GoodsSellPriceMax = 8;
                                        SHB.GoodsSoldPerHour = 23;

                                        SHB.PeopleNeedded = 5;
                                        SHB.WageperWorker = 1;
                                        SHB.ChanceOfDeath = 33;
                                        SHB.ChanceToStopOnDeath = 2;
                                        break;
                                    case 2:
                                        SHB.GoodsToSell = Shoptype.Weapons;
                                        SHB.GoodsSellPricemin = 10;
                                        SHB.GoodsSellPriceMax = 12;
                                        SHB.GoodsSoldPerHour = 3;

                                        SHB.PeopleNeedded = 3;
                                        SHB.WageperWorker = 1;
                                        SHB.ChanceOfDeath = 0;
                                        SHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 3:
                                        SHB.GoodsToSell = Shoptype.Equipment;
                                        SHB.GoodsSellPricemin = 15;
                                        SHB.GoodsSellPriceMax = 20;
                                        SHB.GoodsSoldPerHour = 3;

                                        SHB.PeopleNeedded = 4;
                                        SHB.WageperWorker = 1;
                                        SHB.ChanceOfDeath = 0;
                                        SHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 4:
                                        SHB.GoodsToSell = Shoptype.Water;
                                        SHB.GoodsSellPricemin = 3;
                                        SHB.GoodsSellPriceMax = 4;
                                        SHB.GoodsSoldPerHour = 12;

                                        SHB.PeopleNeedded = 2;
                                        SHB.WageperWorker = 1;
                                        SHB.ChanceOfDeath = 0;
                                        SHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 5:
                                        SHB.GoodsToSell = Shoptype.Fuel;
                                        SHB.GoodsSellPricemin = 3;
                                        SHB.GoodsSellPriceMax = 5;
                                        SHB.GoodsSoldPerHour = 10;

                                        SHB.PeopleNeedded = 1;
                                        SHB.WageperWorker = 1;
                                        SHB.ChanceOfDeath = 15;
                                        SHB.ChanceToStopOnDeath = 0;
                                        break;
                                }

                                CityManager.jobsMax += SHB.PeopleMax;
                                CityManager.JobsAvalible += SHB.PeopleMax;
                            }
                            else if (BuildHolder.GetComponent<IndustialLocation>())
                            {

                                IndustialLocation IHB = BuildHolder.GetComponent<IndustialLocation>();
                                int Randomnum = Random.Range(0, 5);

                                switch (Randomnum)
                                {
                                    case 0:
                                        IHB.GoodsToCreate = Industrytype.BakedGoods;
                                        IHB.GoodsSellPricemin = 4;
                                        IHB.GoodsSellPriceMax = 7;
                                        IHB.GoodsSoldPerHour = 8;

                                        IHB.PeopleMax = 20;
                                        IHB.PeopleNeedded = 7;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 0;
                                        break;
                                    case 1:
                                        IHB.GoodsToCreate = Industrytype.Clothes;
                                        IHB.GoodsSellPricemin = 5;
                                        IHB.GoodsSellPriceMax = 8;
                                        IHB.GoodsSoldPerHour = 23;

                                        IHB.PeopleMax = 6;
                                        IHB.PeopleNeedded = 5;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 33;
                                        IHB.ChanceToStopOnDeath = 2;
                                        break;
                                    case 2:
                                        IHB.GoodsToCreate = Industrytype.Weapons;
                                        IHB.GoodsSellPricemin = 10;
                                        IHB.GoodsSellPriceMax = 12;
                                        IHB.GoodsSoldPerHour = 3;

                                        IHB.PeopleMax = 7;
                                        IHB.PeopleNeedded = 3;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 0;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 3:
                                        IHB.GoodsToCreate = Industrytype.Equipment;
                                        IHB.GoodsSellPricemin = 15;
                                        IHB.GoodsSellPriceMax = 20;
                                        IHB.GoodsSoldPerHour = 3;

                                        IHB.PeopleMax = 12;
                                        IHB.PeopleNeedded = 4;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 0;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 4:
                                        IHB.GoodsToCreate = Industrytype.Water;
                                        IHB.GoodsSellPricemin = 3;
                                        IHB.GoodsSellPriceMax = 4;
                                        IHB.GoodsSoldPerHour = 12;

                                        IHB.PeopleMax = 8;
                                        IHB.PeopleNeedded = 2;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 0;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 5:
                                        IHB.GoodsToCreate = Industrytype.Fuel;
                                        IHB.GoodsSellPricemin = 3;
                                        IHB.GoodsSellPriceMax = 5;
                                        IHB.GoodsSoldPerHour = 10;

                                        IHB.PeopleMax = 3;
                                        IHB.PeopleNeedded = 1;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 15;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 6:
                                        IHB.GoodsToCreate = Industrytype.LeatherWork;
                                        IHB.GoodsSellPricemin = 3;
                                        IHB.GoodsSellPriceMax = 5;
                                        IHB.GoodsSoldPerHour = 10;

                                        IHB.PeopleMax = 3;
                                        IHB.PeopleNeedded = 1;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 15;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 7:
                                        IHB.GoodsToCreate = Industrytype.Mines;
                                        IHB.GoodsSellPricemin = 3;
                                        IHB.GoodsSellPriceMax = 5;
                                        IHB.GoodsSoldPerHour = 10;

                                        IHB.PeopleMax = 3;
                                        IHB.PeopleNeedded = 1;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 15;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 8:
                                        IHB.GoodsToCreate = Industrytype.StoneWork;
                                        IHB.GoodsSellPricemin = 3;
                                        IHB.GoodsSellPriceMax = 5;
                                        IHB.GoodsSoldPerHour = 10;

                                        IHB.PeopleMax = 3;
                                        IHB.PeopleNeedded = 1;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 15;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                    case 9:
                                        IHB.GoodsToCreate = Industrytype.Agricultural;
                                        IHB.GoodsSellPricemin = 3;
                                        IHB.GoodsSellPriceMax = 5;
                                        IHB.GoodsSoldPerHour = 10;

                                        IHB.PeopleMax = 3;
                                        IHB.PeopleNeedded = 1;
                                        IHB.WageperWorker = 1;
                                        IHB.ChanceOfDeath = 15;
                                        IHB.ChanceToStopOnDeath = 0;
                                        break;
                                }
                            }
                            else
                            {
                                Debug.Log("Missing Extra building locations");
                            }
                        }
                    }
                    else
                    {
                        Debug.Log("Not Enough money by £" + (SelectedBuilding.GetComponent<BaseBuilding>().CostToBuild - CityManager.Money));
                        PhantomObj.GetComponent<PhantomScript>().BuildIsClear = false;
                    }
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
    #endregion UI
    #region UI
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
        Moneytext.text = "£" + CityManager.Money.ToString();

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

    public void ToolTip()
    {
        ToolTipIns.transform.position = MousePos + Ofset;
    }

    public void ShowToolTip(int Type, Vector2 Ofset)
    {
        ToolTipIns.SetActive(true);

        ActiveTipScreen = Type;

        switch (Type)
        {
            case 0:
                //Money
                break;
            case 1:
                break;
        }
    }
    public void ActiveTooltip()
    {
        switch(ActiveTipScreen)
        {
            case 0:
                if (CityManager.Profit >= 0)
                {
                    ToolTipIns.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = "+£" + CityManager.Profit.ToString();
                }
                else if (CityManager.Profit <= -1)
                    ToolTipIns.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = "-£" + CityManager.Profit.ToString();
                break;
        }
    }
    public void HideToolTip()
    {
        ToolTipIns.SetActive(false);
    }

    #endregion
}
