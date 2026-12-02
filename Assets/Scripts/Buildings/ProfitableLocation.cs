using JetBrains.Annotations;
using Unity.Multiplayer.PlayMode;
using UnityEngine;

public class ProfitableLocation : BaseBuilding
{
    [Header("Production")]
    public int GoodsSellPricemin, GoodsSellPrice, GoodsSellPriceMax;
    public float GoodsSoldPerHour;
    public int PeopleNeedded;

    [Header("Buisness")]
    public int Profitmargines;
    public int Income;
    public int Costs;
    public int WageperWorker;
    public int LocationBalance;

    public int RetailCost;

    [Header("DeathChance")]
    public int ChanceOfDeath;
    public int ChanceToStopOnDeath;

    [Header("TimeLoggin")]
    public int BuildingActive;
    public int TotalWorkedHours;
    public int TotalActiveHours;

    public float IncomeHolder;
    public void NewWorkDay()
    {
        TotalWorkedHours = 0;
        TotalActiveHours = 0;
        IncomeHolder = 0;
        Costs = 0;
    }
    public void WorkTime()
    {
        TotalWorkedHours++;

        int cod =Random.Range(0, 175000); //Chance of Death
        int ctsod = Random.Range(0, 100); // Chance to stop on death

        GoodsSellPrice = Random.Range(GoodsSellPricemin, GoodsSellPriceMax);
        //Income per hour
        if (PeopleCurrent == PeopleNeedded)
        {
            IncomeHolder = GoodsSellPrice * GoodsSoldPerHour;
        }
        else
        {
            IncomeHolder = GoodsSellPrice * (GoodsSoldPerHour * (PeopleCurrent / PeopleNeedded));
        }

        //Chance of Death
        if (cod <= ChanceOfDeath && PeopleCurrent > 0)
        {
            PeopleCurrent--;


            if(ctsod <= ChanceToStopOnDeath)
            {
                TotalActiveHours++;
            }
        }
        else
        {
            TotalActiveHours++;
        }

        //Wages PerHour
        Costs += PeopleCurrent * WageperWorker;
    }

    public void EndWorkDay()
    {
        // sees the profit margines
        Income += Mathf.FloorToInt(IncomeHolder);

        //building cost
        Costs += CostOfUpKeep;

        Profitmargines = Income - Costs;
        LocationBalance += Profitmargines;
    }
}
