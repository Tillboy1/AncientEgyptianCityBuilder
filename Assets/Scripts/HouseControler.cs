using System.Collections.Generic;
using UnityEngine;

public class HouseControler : MonoBehaviour
{
    public int PeopleAvalable;
    public List<int> PeopleLiving;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

public class IndividualPerson
{
    public string Name;
    public AgeGroup Agegroup;
    public Education EdLevel;
    public int Gender;
    public int Ocupation;

    public int LifestyleCost;
    public int OcupationPay;
    public int Profit;

    public class Person
    {
        public string Name; 
        public AgeGroup Agegroup;
        public Education EdLevel;
        public int Gender;
        public int Ocupation;

        public int LifestyleCost;
        public int OcupationPay;
        public int Profit;

        public void Check()
        {
            //Name = IndividualPerson.Name
        }
    }

    public enum Education
    {
        Uneducated,
        Aprentace,
        Worker,
        Specialist
    }
    public enum AgeGroup
    {
        Child,
        Teen,
        Adult,
        Elder
    }
}
