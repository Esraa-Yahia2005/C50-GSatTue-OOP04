
using System;

namespace Assignment4_oop
{
    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
       // private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking Code cannot be empty.");

                trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");

                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");

                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery Fee cannot be negative.");

                deliveryFee = value;
            }
        }

        //public DeliveryAddress Destination
        //{
        //    get { return destination; }
        //    set
        //    {
        //        destination = value;
        //    }
        //}

        public Shipment()
        {
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, decimal weight)
        {
            TrackingCode = trackingCode;
            Weight = weight;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        #region Q1

        public virtual decimal EstimatedCost
        {
            get { return Weight * 10; }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        #endregion
    }
}
