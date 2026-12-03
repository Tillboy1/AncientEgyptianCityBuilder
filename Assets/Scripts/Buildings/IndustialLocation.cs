using UnityEditor.Rendering;
using UnityEngine;

public class IndustialLocation : ProfitableLocation
{
    public Industrytype GoodsToCreate;

    public override void EndWorkDay()
    {
        float SalesPercent = Manager.SalesTaxIndustry / 100;

        Debug.Log("Industry got a income of " + IncomeHolder + " * (" + SalesPercent + ")");
        float aftertax = IncomeHolder * SalesPercent;

        Debug.Log("after tax is " + aftertax + " with a sales tax for the industry of " + SalesPercent);
        // sees the profit margines
        Income += Mathf.FloorToInt(aftertax);
        Debug.Log("which got reduced down to " + Income + " after taxes");
        base.EndWorkDay();
    }
    public void StaticType()
    {
        int temp = 0;
        switch (GoodsToCreate)
        {
            case Industrytype.BakedGoods:
                temp = 0;
                break;
            case Industrytype.Clothes:
                temp = 1;
                break;
            case Industrytype.Weapons:
                temp = 2;
                break;
            case Industrytype.Equipment:
                temp = 3;
                break;
            case Industrytype.Water:
                temp = 4;
                break;
            case Industrytype.Fuel:
                temp = 5;
                break;
            case Industrytype.LeatherWork:
                temp = 6;
                break;
            case Industrytype.Mines:
                temp = 7;
                break;
            case Industrytype.StoneWork:
                temp = 8;
                break;
            case Industrytype.Agricultural:
                temp = 9;
                break;
        }
        SetProfession(temp);
    }
    public void SetProfession(int Randomnum)
    {
        switch (Randomnum)
        {
            case 0:
                GoodsToCreate = Industrytype.BakedGoods;
                GoodsSellPricemin = 4;
                GoodsSellPriceMax = 7;
                GoodsSoldPerHour = 8;

                PeopleMax = 20;
                PeopleNeedded = 7;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                break;
            case 1:
                GoodsToCreate = Industrytype.Clothes;
                GoodsSellPricemin = 5;
                GoodsSellPriceMax = 8;
                GoodsSoldPerHour = 23;

                PeopleMax = 6;
                PeopleNeedded = 5;
                WageperWorker = 1;
                ChanceOfDeath = 33;
                ChanceToStopOnDeath = 2;
                break;
            case 2:
                GoodsToCreate = Industrytype.Weapons;
                GoodsSellPricemin = 10;
                GoodsSellPriceMax = 12;
                GoodsSoldPerHour = 3;

                PeopleMax = 7;
                PeopleNeedded = 3;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                ChanceToStopOnDeath = 0;
                break;
            case 3:
                GoodsToCreate = Industrytype.Equipment;
                GoodsSellPricemin = 15;
                GoodsSellPriceMax = 20;
                GoodsSoldPerHour = 3;

                PeopleMax = 12;
                PeopleNeedded = 4;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                ChanceToStopOnDeath = 0;
                break;
            case 4:
                GoodsToCreate = Industrytype.Water;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 4;
                GoodsSoldPerHour = 12;

                PeopleMax = 8;
                PeopleNeedded = 2;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                ChanceToStopOnDeath = 0;
                break;
            case 5:
                GoodsToCreate = Industrytype.Fuel;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 5;
                GoodsSoldPerHour = 10;

                PeopleMax = 3;
                PeopleNeedded = 1;
                WageperWorker = 1;
                ChanceOfDeath = 15;
                ChanceToStopOnDeath = 0;
                break;
            case 6:
                GoodsToCreate = Industrytype.LeatherWork;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 5;
                GoodsSoldPerHour = 10;

                PeopleMax = 3;
                PeopleNeedded = 1;
                WageperWorker = 1;
                ChanceOfDeath = 15;
                ChanceToStopOnDeath = 0;
                break;
            case 7:
                GoodsToCreate = Industrytype.Mines;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 5;
                GoodsSoldPerHour = 10;

                PeopleMax = 3;
                PeopleNeedded = 1;
                WageperWorker = 1;
                ChanceOfDeath = 15;
                ChanceToStopOnDeath = 0;
                break;
            case 8:
                GoodsToCreate = Industrytype.StoneWork;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 5;
                GoodsSoldPerHour = 10;

                PeopleMax = 3;
                PeopleNeedded = 1;
                WageperWorker = 1;
                ChanceOfDeath = 15;
                ChanceToStopOnDeath = 0;
                break;
            case 9:
                GoodsToCreate = Industrytype.Agricultural;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 5;
                GoodsSoldPerHour = 10;

                PeopleMax = 3;
                PeopleNeedded = 1;
                WageperWorker = 1;
                ChanceOfDeath = 15;
                ChanceToStopOnDeath = 0;
                break;
        }
    }
}

public enum Industrytype
{
    BakedGoods,
    Clothes,
    Weapons,
    Equipment,
    Water,
    Fuel,
    LeatherWork,
    Mines,
    StoneWork,
    Agricultural
}
