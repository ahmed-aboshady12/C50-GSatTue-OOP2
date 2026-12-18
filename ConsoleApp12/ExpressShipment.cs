using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp12
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string name) : base(name) 
        {
            ExtraFee = 0;
        }
        private decimal ExtraFee;
        public decimal extraFee
        {
            get
            {
                return this.ExtraFee;
            }
            set
            {
                if (value >=0)
                    this.ExtraFee = value;
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5) + ExtraFee;

            }
        }
    }
}
