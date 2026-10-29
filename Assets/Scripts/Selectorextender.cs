using UnityEngine;

public class Selectorextender : MonoBehaviour
{
    public CityUI CityUI;
    public void ChooseBuilding(GameObject GO)
    {
        CityUI.SelectedBuilding = GO;
    }
}
