using UnityEngine;

public class HouseLocaton : BaseBuilding
{
    public bool HadFirstPop;
    public int DayOfPopIncrease; 

    public void CheckAmount()
    {
        Debug.Log(PeopleCurrent);
    }
}
