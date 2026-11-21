using UnityEngine;

public class IndustialLocation : ProfitableLocation
{
    public Industrytype GoodsToCreate;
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
