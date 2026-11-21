using UnityEngine;

public class ShopLocation : ProfitableLocation
{
    public Shoptype GoodsToSell;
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
