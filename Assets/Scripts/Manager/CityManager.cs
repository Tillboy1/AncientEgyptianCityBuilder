using UnityEngine;

public class CityManager : MonoBehaviour
{
    [Header("Basics")]
    public string CityName;
    public int Population;
    public int MaxPopulation;
    public int Money;
    public int Happiness;
    public int MaxHappiness;

    [Header("Money")]
    public int Profit;
    public int Expendatures;

    public int MoneyChange;

    [Header("Playspeed")]
    public bool IsPlaying;
    public int PlaySpeed;

    [Header("Progression")]
    public string MilestoneName;
    public string[] MilestonesNames;
    public int[] milestoneLevel;
    public int Skillpoints;

    [Header("Resources")]
    public int FuelCurrent;
    public int FuelProduction;
    public int FuelMax;

    public int WaterCurrent;
    public int WaterProduction;
    public int WaterMax;

    public int FoodCurrent;
    public int FoodProduction;
    public int FoodMax;

    [Header("Demands")]
    public float DemandForHouses;
    public float DemandForStores;
    public float DemandForIndustry;

    public int HousesAvalable;
    public int StoresAvalable;
    public int IndustryAvalable;

    public int StoresTaken;
    public int IndustryTaken;

    public int JobsAvalable;
    public int jobsTaken;

    public int PopulationAvalablity;
    public int ShopsAvalablity;
    public int IndustryAvalablity;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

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

    public void AddBuilding(GameObject GO)
    {

    }

    public void RemoveBuilding(GameObject GO)
    {


        Destroy(GO);
    }

    public void CheckDemands()
    {
        PopulationAvalablity = (int) ((MaxPopulation - Population) / 2);
        ShopsAvalablity = (int) ((StoresAvalable - StoresTaken) / 2);
        IndustryAvalablity = (int)((IndustryAvalable - IndustryTaken) / 2);
        #region Housing
        if ((Population >= PopulationAvalablity) && (PopulationAvalablity < MaxPopulation))
        {
            DemandForHouses = 0.8f;
        }
        else if(Population == MaxPopulation)
        {
            DemandForHouses = 1;
        }
        if(Population < PopulationAvalablity)
        {
            DemandForHouses = 0f;
        }
        #endregion
        #region Shops
        #endregion
        #region industry
        #endregion
    }
}
