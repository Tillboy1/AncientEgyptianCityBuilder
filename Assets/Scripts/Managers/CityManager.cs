using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CityManager : MonoBehaviour
{
    [Header("Basics")]
    public string CityName;
    public int Population;
    public int MaxPopulation;
    public int Money;
    public int Happiness;
    public int MaxHappiness;

    public int Profit;
    public int Expendatures;

    [Header("Data")]
    public List<HouseLocaton> HouseLocatons = new List<HouseLocaton>();
    public List<ProfitableLocation> profitableLocations = new List<ProfitableLocation>();

    [Header("Playspeed")]
    public bool IsPlaying;
    public int PlaySpeed;

    public float CurrentTimeOfDay = 0;
    public int lengthofDay = 1440;

    public bool WorkStarted;
    public int LastWorkingHour;

    public GameObject SkyLight;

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
        SkyLight.transform.rotation = Quaternion.Euler(360 * (CurrentTimeOfDay / lengthofDay) - 90, 0, 0);
    }

    void Update()
    {
        if (IsPlaying)
        {
            GameTime();
        }
    }

    public void GameTime()
    {
        CurrentTimeOfDay += (2 * PlaySpeed) * Time.deltaTime;

        int Hours = Mathf.FloorToInt(CurrentTimeOfDay / 60);
        int minutes = Mathf.FloorToInt(CurrentTimeOfDay % 60);

        if(CurrentTimeOfDay >= lengthofDay)
        {
            CurrentTimeOfDay = 0;
            Hours = 0;
            minutes = 0;
        }



        SkyLight.transform.rotation = Quaternion.Euler(360 * (CurrentTimeOfDay / lengthofDay) - 90, 0, 0);
        //Working
        if(Hours == 6 && minutes == 0 && !WorkStarted)
        {
            WorkStarted = true;

            Debug.Log("new working day");
            for (int i = 0; i < profitableLocations.Count; i++)
            {
                profitableLocations[i].NewWorkDay();
            }
        }
        if (Hours > LastWorkingHour && WorkStarted)
        {
            LastWorkingHour = Hours;

            Debug.Log("Working Hour");

            for (int i = 0; i < profitableLocations.Count; i++)
            {
                profitableLocations[i].WorkTime();
            }
        }
        if(Hours == 23 && minutes == 50 && WorkStarted)
        {
            WorkStarted = false;

            Debug.Log("End of day");
            for (int i = 0; i < profitableLocations.Count; i++)
            {
                profitableLocations[i].EndWorkDay();
            }
        }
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
