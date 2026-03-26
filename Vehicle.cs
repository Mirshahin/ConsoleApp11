using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{
    public class Vehicle
    {
        private string _brand;
        public string Brand 
        { get { return _brand; } 
            set { _brand = value; }
        } 
        private string _model;
        public string Model 
        { get { return _model; } 
            set { _model = value; }
        }
        private int _year;
        public int Year
        {   get { return _year; }
            set
            {
                if (value < 1900)
                {
                    Console.WriteLine($"Xəta: {Brand} {Model} üçün daxil edilən il ({value}) 1900-dən kiçik ola bilməz!");
                }
                else
                {
                    _year = value;
                }

            }
        }
        public Vehicle(string brand, string model, int year)
        {
                Brand= brand;
            Model= model;
            Year= year;
        }
        public virtual string GetInfo()
        {
            return $"Brand: {Brand}, Model: {Model}, Year: {Year}";
        }
       
    }
}
