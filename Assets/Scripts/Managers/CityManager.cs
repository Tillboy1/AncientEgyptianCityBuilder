using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CityManager : MonoBehaviour
{
    [Header("Basics")]
    public string CityName;
    public int Population;
    public List<NPC> People;
    public int MaxPopulation;
    public int Money;
    public int Happiness;
    public int MaxHappiness;

    public int Profit;
    public int Income;
    public int Expendatures;

    [Header("Data")]
    public List<HouseLocaton> HouseLocatons = new List<HouseLocaton>();
    public List<ProfitableLocation> profitableLocations = new List<ProfitableLocation>();

    public int JobsAvalible;
    public int jobsMax;
    public int WorkingPopulation;
    public int peopleWantingwork;

    public int DaysPlayed;
    public GameObject Peopleintpoint;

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

    [Header("Taxes")]
    [Tooltip("percentage of how much the store keeps")]
    public float SalesTaxShops;
    [Tooltip("percentage of how much the buisness keeps")]
    public float SalesTaxIndustry;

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

        //Time Of Day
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
            DaysPlayed++;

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
            BuildingMargines();
        }

        //Checking houses for populcation increase and jobs
        if(Hours >= 6 || Hours <= 1)
        {
            for (int i = 0; i < HouseLocatons.Count; i++)
            {
                //People moving in
                if (HouseLocatons[i].PeopleCurrent == 0)
                {
                    int temp = Random.Range(0, 1000);
                    if (temp == 99)
                    {
                        int temp2 = Random.Range(0, HouseLocatons[i].PeopleMax);
                        HouseLocatons[i].PeopleCurrent = HouseLocatons[i].PeopleCurrent + temp2;
                        peopleWantingwork += temp2;
                        Population += temp2;
                    }
                }
                // Solo Found match
                if(HouseLocatons[i].PeopleCurrent == 1)
                {
                    int temp = Random.Range(0, 10000);
                    if(temp == 98)
                    {
                        HouseLocatons[i].PeopleCurrent++;
                        Population++;
                        peopleWantingwork++;
                    }
                }
                //People having children
                if (HouseLocatons[i].PeopleCurrent + 2 <= HouseLocatons[i].PeopleMax && HouseLocatons[i].PeopleCurrent >= 2 && (HouseLocatons[i].DayOfPopIncrease <= DaysPlayed + 5 || !HouseLocatons[i].HadFirstPop))
                {
                    HouseLocatons[i].DayOfPopIncrease = DaysPlayed;
                    HouseLocatons[i].PeopleCurrent++;
                    HouseLocatons[i].HadFirstPop = true;
                    Population++;
                    peopleWantingwork++;
                }

                //fining out how many oppenings there are

                if(((JobsAvalible) > 0) && (peopleWantingwork > 0))
                {
                    //Giving people jobs
                    for (int J = 0; J < JobsAvalible; J++)
                    {
                        peopleWantingwork--;
                        WorkingPopulation++;
                        JobsAvalible--;

                        // setting the working population to there locations
                        for (int H = 0; H < profitableLocations.Count; H++)
                        {
                            if (profitableLocations[H].PeopleCurrent < profitableLocations[H].PeopleMax)
                            {
                                profitableLocations[H].PeopleCurrent++;
                                return;
                            }
                        }
                    }
                }

            }
        }
    }

    public void BuildingMargines()
    {
        Income = 0;
        Expendatures = 0;

        //Profit PerBuilding
        for (int i = 0; i < HouseLocatons.Count; i++)
        {
            if(HouseLocatons[i].PeopleCurrent > 0)
            {
                Income += HouseLocatons[i].MorgagePricePerDay;
            }
        }
        for (int i = 0; i < profitableLocations.Count; i++)
        {
            if (profitableLocations[i].PeopleCurrent > 0)
            {
                Income += profitableLocations[i].MorgagePricePerDay;
                Income += profitableLocations[i].RetailCost;          // this is taxes on sold items
            }
        }

        //upkeep
        for (int i = 0; i < HouseLocatons.Count; i++)
        {
            Expendatures += HouseLocatons[i].CostOfUpKeep;
        }
        for (int i = 0; i < profitableLocations.Count; i++)
        {
            Expendatures += profitableLocations[i].CostOfUpKeep;
        }

        Profit = Income - Expendatures;
        Money += Profit;
        Debug.Log("£" + Profit + " was made by the city just today");
    }
    #region TimeControls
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
        IsPlaying = true;
    }
    #endregion
}
