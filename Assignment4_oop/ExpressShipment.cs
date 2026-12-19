
using System;

namespace Assignment4_oop
{
    public class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode, decimal weight)
            : base(trackingCode, weight)
        {
        }

        public override decimal EstimatedCost
        {
            get { return Weight * 20; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }
}
