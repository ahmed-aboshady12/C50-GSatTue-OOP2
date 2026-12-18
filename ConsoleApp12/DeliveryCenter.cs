using ConsoleApp12;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp10
{
    internal class DeliveryCenter
    {
        private Shipment[] shipment;
        private int ctr;
        public DeliveryCenter()
        {
            shipment = new Shipment[20];
            ctr = 0;
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < ctr)
                {
                    return shipment[index];
                }
                return default;
            }
            set
            {
                if (index >= 0 && index < ctr)
                {
                    shipment[index] = value;
                }
            }
        }
        public Shipment this[string name]
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(name))
                {
                    for (int i = 0; i < shipment.Length; i++)
                    {
                        if (name == shipment[i].trackingCode)
                            return shipment[i];
                    }
                }
                return default;
            }

        }
        public bool AddShipment(Shipment s)
        {
            if (ctr < shipment.Length)
            {
                shipment[ctr++] = s;
                return true;
            }
            return false;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < ctr; i++)
            {
                if (shipment[i].trackingCode == trackingCode)
                {
                    for (int j = i; j < ctr - 1; j++)
                    {
                        shipment[j] = shipment[j + 1];
                    }

                    shipment[ctr - 1] = null;
                    ctr--;

                    return true;
                }
            }

            return false;
        }

        // PrintAllShipments
        public void PrintAllShipments()
        {
            for (int i = 0; i < ctr; i++)
            {
                shipment[i].PrintShipment();
            }
        }
    }
}
}
