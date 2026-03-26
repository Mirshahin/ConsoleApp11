using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
public class Garage
    {
        private List<Vehicle> _vehicles;
        public Garage()
        {
            _vehicles = new List<Vehicle>();
        }
        public void AddVehicle(Vehicle a)
        {
            _vehicles.Add(a);
            Console.WriteLine($"{a.Brand} {a.Model} qaraja əlavə edildi.");
        }
        public void ShowAllVehicles()
        {
            Console.WriteLine("\n--- Qarajdakı Nəqliyyat Vasitələri ---");
            foreach (var v in _vehicles)
            {
                Console.WriteLine(v.GetInfo());
            }
            Console.WriteLine("--------------------------------------\n");
        }


    }
}
