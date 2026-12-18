using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    internal class InternationalShipment : Shipment
    {
        public InternationalShipment(string name) : base(name)
        {
        }
        private string  DestinationCountry;
        private decimal CustomsFee;

        public string destinationCountry
        {
            get
            {
                return DestinationCountry;
            }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    DestinationCountry = value;
            }
        }
        public decimal customsFee
        {
            get
            {
                return CustomsFee;
            }
            set
            {
                if (value >= 0)
                {
                    CustomsFee = value;
                }
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5) + CustomsFee;
            }
        }

    }
}
