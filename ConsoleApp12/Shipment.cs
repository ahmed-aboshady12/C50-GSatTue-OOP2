using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    internal class Shipment
    {
        private string TrackingCode;
        private string Description;
        private decimal Weight;
        private decimal DeliveryFee;
        DeliveryAddress d1;
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            d1 = new DeliveryAddress();
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            d1 = destination;
        }

        public string trackingCode
        {
            get { return TrackingCode; }
        }
        public string description
        {
            get
            {
                return Description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Description = value;
            }
        }
        public decimal weight
        {
            get
            {
                return Weight;
            }
            set
            {
                if (Weight > 0)
                    weight = Weight;
            }
        }
        public decimal deliveryFee
        {
            get
            {
                return DeliveryFee;
            }
        }
        public DeliveryAddress Destination
        {
            get
            {
                return d1;
            }
            set
            {
                d1 = value;
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public void UpdateDeliveryFee(decimal deliveryFee)
        {
            if (deliveryFee > 0)
            {
                DeliveryFee = deliveryFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode : {TrackingCode}, Descripsion : {Description}, Weight : {Weight}" +
                $"Deliveryfee {DeliveryFee}, adress {d1.getFullAdress()}");
        }
    }
}
