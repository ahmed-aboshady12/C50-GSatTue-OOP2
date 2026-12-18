using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int BuildingNumber;
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.BuildingNumber = buildingNumber;
        }
        public string getFullAdress()
        {
            return $"city : {city}, street : {street}, BuildingNumber : {BuildingNumber}";
        }
    }
}
