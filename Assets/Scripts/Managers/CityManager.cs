using UnityEngine;
using UnityEngine.InputSystem;

public class CityManager : MonoBehaviour
{
    [Header("Basics")]
    public string CityName;
    public int Population;
    public int Money;
    public int Happiness;
    public int MaxHappiness;

    public int Profit;
    public int Expendatures;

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
        else if(IsPlaying)
        {
            PlaySpeed++;
        }
        else
        {
            PlayPause();
        }

        Debug.Log(PlaySpeed);
    }
    public void SpeedSet(int number)
    {
        PlaySpeed = number;
    }
}
