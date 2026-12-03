using UnityEngine;

public class ShopLocation : ProfitableLocation
{
    public Shoptype GoodsToSell;

    public override void EndWorkDay()
    {
        // sees the profit margines
        Income += Mathf.FloorToInt(IncomeHolder * (Manager.SalesTaxIndustry / 100));
        base.EndWorkDay();
    }

    public void StaticType()
    {
        int temp = 0;
        switch (GoodsToSell)
        {
            case Shoptype.Food:
                temp = 0;
                break;
            case Shoptype.Clothes:
                temp = 1;
                break;
            case Shoptype.Weapons:
                temp = 2;
                break;
            case Shoptype.Equipment:
                temp = 3;
                break;
            case Shoptype.Water:
                temp = 4;
                break;
            case Shoptype.Fuel:
                temp = 5;
                break;
        }
        SetProffesion(temp);
    }
    public void SetProffesion(int Randomnum)
    {
        switch (Randomnum)
        {
            case 0:
                GoodsToSell = Shoptype.Food;
                GoodsSellPricemin = 4;
                GoodsSellPriceMax = 7;
                GoodsSoldPerHour = 8;

                PeopleNeedded = 7;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                break;
            case 1:
                GoodsToSell = Shoptype.Clothes;
                GoodsSellPricemin = 5;
                GoodsSellPriceMax = 8;
                GoodsSoldPerHour = 23;

                PeopleNeedded = 5;
                WageperWorker = 1;
                ChanceOfDeath = 33;
                ChanceToStopOnDeath = 2;
                break;
            case 2:
                GoodsToSell = Shoptype.Weapons;
                GoodsSellPricemin = 10;
                GoodsSellPriceMax = 12;
                GoodsSoldPerHour = 3;

                PeopleNeedded = 3;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                ChanceToStopOnDeath = 0;
                break;
            case 3:
                GoodsToSell = Shoptype.Equipment;
                GoodsSellPricemin = 15;
                GoodsSellPriceMax = 20;
                GoodsSoldPerHour = 3;

                PeopleNeedded = 4;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                ChanceToStopOnDeath = 0;
                break;
            case 4:
                GoodsToSell = Shoptype.Water;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 4;
                GoodsSoldPerHour = 12;

                PeopleNeedded = 2;
                WageperWorker = 1;
                ChanceOfDeath = 0;
                ChanceToStopOnDeath = 0;
                break;
            case 5:
                GoodsToSell = Shoptype.Fuel;
                GoodsSellPricemin = 3;
                GoodsSellPriceMax = 5;
                GoodsSoldPerHour = 10;

                PeopleNeedded = 1;
                WageperWorker = 1;
                ChanceOfDeath = 15;
                ChanceToStopOnDeath = 0;
                break;
        }
    }
}

public enum Shoptype
{
    Food,
    Clothes,
    Weapons,
    Equipment,
    Water,
    Fuel,
}
