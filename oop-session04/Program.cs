using oop_session04.interfaces;

namespace oop_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //#region Part 01 — Theoretical Questions

            //#region Q1
            //Console.WriteLine("---------a---------");
            //Console.WriteLine("the abstraction is the process of hiding the implementation details of an object and showing only the essential features.");
            //Console.WriteLine("---------b---------");
            //Console.WriteLine("because abstraction reduces complexity/ hides unnecessary details/flexibility.");
            //#endregion
            //#region Q2
            //Console.WriteLine("---------------------------------------------Q2-------------------------------------------------------------------------");
            //Console.WriteLine("---------a---------");
            //Console.WriteLine("abstract class can have fields,class can can inherit one abstract class,can have constructors\n" +
            //                  "interface cannot have fields,class can  implement interface, cannot have constructors");
            //Console.WriteLine("---------b---------");
            //Console.WriteLine("when class want to implement multiple contracts, they can implement multiple interfaces.");
            //Console.WriteLine("---------c---------");
            //Console.WriteLine("no not supported to inherit multiple abstract classes\n" +
            //                  "yes class can implemrnt multiple interfaces.");
            //#endregion
            //#endregion






            #region Part 02 — Practical

            Console.WriteLine("-------a------");
            StandardShipment stander = new StandardShipment("ST123", "Standard Shipment", 10.5, 15.99m, new DeliveryAddress("123 Main St", "Cityville", 9999));

            Console.WriteLine("-------b------");
            ExpressShipment express = new ExpressShipment("EX456", "Express, Shipment", 5.2, 25.99m, new DeliveryAddress("456 Elm St", "Townsville", 8888), 10.00m);

            Console.WriteLine("-------c------");
            InternationalShipment international = new InternationalShipment("INT789", "International Shipment", 8.3, 30.99m, new DeliveryAddress("789 Oak St", "Villageville", 7777), "Canada", 5.00m);

            Console.WriteLine("-------d------");

            DeliveryCenter center = new DeliveryCenter();

            center.AddShipment(stander);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("-------e------");

            center.PrintAllShipments();

            Console.WriteLine("-------f------");
            center.PrintTrackingStatuses();

            Console.WriteLine("-------g------");
            center.PrintInsuranceCosts();

            Console.WriteLine("-------h------");
            ITrackable[] tracshipment = { stander, express, international };

            foreach (ITrackable shipment in tracshipment)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
                Console.WriteLine("-----------------------------");
            }
            Console.WriteLine("-------i------");

            IInsurable[] insurableShipments = { stander, express, international };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()}");
                Console.WriteLine("-----------------------------");
            }


            #endregion
        }
    }
}
