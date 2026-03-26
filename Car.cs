using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
   internal class Car : Vehicle
    {
        private string _fuelType;
        public string FuelType

        { get { return _fuelType; }
            set { _fuelType = value; }
        }
        private int _doorCount;
        public int DoorCount
        { get { return _doorCount; }
        set { _doorCount = value; }
        }
        public Car(string brand, string model, int year, string fuelType, int doorCount)
             : base(brand, model, year)
        {
            FuelType = fuelType;
            DoorCount = doorCount;
        }

       
        public override string GetInfo()
        {
            return base.GetInfo() + $", Fuel Type: {FuelType}, Door Count: {DoorCount}";
        }
    }
}

