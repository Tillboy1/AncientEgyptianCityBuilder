using UnityEngine;

public class ShopLocation : BaseBuilding
{
    public Shoptype GoodsToSell;
    public int Profitmargines;
    public int Income;
    public int Costs;
    public int WageperWorker;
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
