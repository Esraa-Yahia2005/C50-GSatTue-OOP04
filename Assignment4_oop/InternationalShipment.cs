
using System;

namespace Assignment4_oop
{
    public class InternationalShipment : Shipment, IInsurable
    {
        public InternationalShipment(string trackingCode, decimal weight)
            : base(trackingCode, weight)
        {
        }

        public override decimal EstimatedCost
        {
            get { return Weight * 30; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
