
using System.Diagnostics.Contracts;

namespace Assignment4_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part1


            //Q1 Abstraction
            //a) What is Abstraction in Object - Oriented Programming?
            //Abstraction means hiding unnecessary details and showing only the important features of an object

            //b) Why is abstraction considered one of the four pillars of OOP?
            //Because it makes the code simpler, easier to understand, and hides complex implementation details.

            //Q2 Abstract Classes vs.Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            //An Abstract Class can have abstract and normal methods, and constructors.
            //An Interface defines a contract that a class must follow.


            //b) When would you choose an Interface instead of an Abstract Class?
            //When different classes need to share the same behavior but don't need to share a common parent class.

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //No, a class cannot inherit from multiple abstract classes in C#.
            //Yes, a class can implement multiple interfaces
            #endregion

            // a, b, c: Create shipments

            StandardShipment s1 = new StandardShipment("SH001", 5);

            ExpressShipment s2 = new ExpressShipment("SH002", 5);

            InternationalShipment s3 = new InternationalShipment("SH003", 5);

            // Create DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            // d: Add all shipments
            deliveryCenter.AddShipment(s1);
            deliveryCenter.AddShipment(s2);
            deliveryCenter.AddShipment(s3);

            // e: Print all shipment details
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            deliveryCenter.PrintAllShipments();

            // f: Print tracking status
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");

            deliveryCenter.PrintTrackingStatuses();

            // g: Print insurance cost
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");

            DeliveryReport report = new DeliveryReport();

            report.PrintInsurance(s1);
            report.PrintInsurance(s2);
            report.PrintInsurance(s3);

            // h: ITrackable array
            ITrackable[] trackables = { s1, s2};

            Console.WriteLine("==========================================");

            foreach (ITrackable item in trackables)
            {
                Console.WriteLine(item.GetTrackingStatus());
            }

            // i: IInsurable array
            IInsurable[] insurables = { s1, s2, s3 };

            foreach (IInsurable item in insurables)
            {
                Console.WriteLine(item.CalculateInsurance());
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully");
        }
    }
}
