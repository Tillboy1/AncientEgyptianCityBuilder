using JetBrains.Annotations;
using System.Linq;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public string Name;
    private string[] NamesM = new string[] { "Ahmose", "Amenhotep", "Djoser", "Imhotep", "Khufu ", "Ptahhotep", "Ramesses", "Thutmose", "Tutankhamun" };
    private string[] NamesF = new string[] { "Ankhesenamun", "Hatshepsut", "Merit-Amun", "Meresankh", "Mutemwiya", "Nefertari", "Nefertiti", "Neferet", "Tiye"};
    public AgeGroups Age;
    public bool isGuy = false;
    public int CurrentAgePercentage = 0;


    public GameObject Home;
    public GameObject Work;
    public int Money;
    public int HappinessVal;

    public void CreateData(bool AbleToBeOther)
    {
        int temp = Random.Range(0, 4);
        // Gender and name
        if(temp <= 2)
        {
            isGuy = true;
            int temp2 = Random.Range(0, NamesM.Length);
            Name = NamesM[temp2];
        }
        else
        {
            isGuy = false;
            int temp2 = Random.Range(0, NamesF.Length);
            Name = NamesF[temp2];
        }

        //Age
        if (AbleToBeOther)
        {
            int temp3 = Random.Range(0, 3);
            Debug.Log(temp3);
            switch (temp3)
            {
                case 0:
                    Age = AgeGroups.Child;
                    break;
                case 1:
                    Age = AgeGroups.Adult;
                    break;
                case 2:
                    Age = AgeGroups.Adult;
                    break;
                case 3:
                    Age = AgeGroups.Elderly;
                    break;
            }
        }

        Money = Random.Range(0, 150);
    }
}


public enum AgeGroups
{
    Child,
    Adult,
    Elderly,
}