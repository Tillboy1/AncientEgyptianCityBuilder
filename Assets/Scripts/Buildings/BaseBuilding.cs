using UnityEngine;
using System.Collections.Generic;

public class BaseBuilding : MonoBehaviour
{
    public int BuildingID;
    public CityManager Manager;

    public int PeopleMax;
    public int PeopleCurrent;
    public int CartsMax;
    public int CartsCurrent;

    [Header("Building")]
    public int CostToBuild;
    public bool InBuildMode;
    public bool BuildIsClear = true;
    public GameObject Ground;

    [Header("Happyness")]
    public int happynessScrore;

    public int MorgagePricePerDay;
    public int CostOfUpKeep;

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject != Ground)
        {
            BuildIsClear = false;
        }
    }
}
