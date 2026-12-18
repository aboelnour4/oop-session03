//using Assignment_01_OOP_C50;
//using System.Numerics;
//using System.Xml.Linq;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace Assignment_3_OOP
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {

//            #region Part 1

//            //--------Q1
//            //a)  What is the difference between Method Overloading and Method Overriding?

//            //Method Overloading
//            //Method Overloading  having multiple methods with the same name but different parameters in the same class

//            //Method Overriding
//            //Method Overriding  redefining a method in a child class that already exists in the parent class The method must have
//            //the same name and parameters and the parent method must be virtual or abstract
//            //-------------------------------------------------------------

//            // b)  What is the difference between Static Binding and Dynamic Binding? 

//            //Static Binding

//            //Static Binding the method call is determined at compile time it is commonly used with method overloading and non -virtual methods

//            //Dynamic Binding
//            //Dynamic Binding the method call is determined at runtime depending on the actual object type it is used with method overriding and virtual methods
//            //---------------------------------------------------------------------------------------------------------------------
//            //---------------------------------------------------------------------------------------------------------------------
//            //-------Q2

//            // Q2 Sealed Classes and Methods
//            //a)  What is the purpose of the sealed keyword when applied to a class? 
//            //b)  What is the difference between a sealed class and a sealed method?
//            //c)  Can a sealed method be overridden? Why? 
//            //----------------------Answer---------------------------------
//            // a)The sealed keyword prevents a class from being inherited by other classes
//            // b)sealed class prevents other classes from inheriting from while a sealed method prevents derived classes from overriding that method again
//            //c)no a sealed method cannot be overridden again because the sealed keyword prevents derived classes from changing its implementation
//            #endregion



//            #region part 2




            
//            {
//                Driver driver = new Driver(
//                    1,
//                    "Ahmed Mohamed",
//                    "01012345678"
//                );

//                // b. Create a DeliveryCenter
//                DeliveryCenter center =
//                    new DeliveryCenter("Main Delivery Center");

//                // c. Assign Driver to DeliveryCenter
//                center.Driver = driver;

//                // Create Addresses
//                DeliveryAddress address1 =
//                    new DeliveryAddress("Cairo", "Nasr City", 10);

//                DeliveryAddress address2 =
//                    new DeliveryAddress("Giza", "October", 20);

//                DeliveryAddress address3 =
//                    new DeliveryAddress("Alexandria", "Miami", 30);

//                // d. Create StandardShipment
//                StandardShipment standard = new StandardShipment(
//                    "S001",
//                    "Books",
//                    2m,
//                    50m,
//                    address1
//                );

//                // e. Create ExpressShipment
//                ExpressShipment express = new ExpressShipment(
//                    "S002",
//                    "Laptop",
//                    3m,
//                    60m,
//                    address2,
//                    25m
//                );

//                // f. Create InternationalShipment
//                InternationalShipment international =
//                    new InternationalShipment(
//                        "S003",
//                        "Mobile",
//                        4m,
//                        70m,
//                        address3,
//                        "Germany",
//                        30m
//                    );

//                // Create PriorityInternationalShipment
//                PriorityInternationalShipment priority =
//                    new PriorityInternationalShipment(
//                        "S004",
//                        "Computer",
//                        5m,
//                        80m,
//                        address1,
//                        "France",
//                        40m
//                    );

//                // Create CompletedShipment
//                CompletedShipment completed = new CompletedShipment(
//                    "S005",
//                    "Documents",
//                    1m,
//                    30m,
//                    address2
//                );

//                // g. Add all shipments to DeliveryCenter
//                center.AddShipment(standard);
//                center.AddShipment(express);
//                center.AddShipment(international);
//                center.AddShipment(priority);
//                center.AddShipment(completed);

//                // h. Print all shipments
//                Console.WriteLine("===== Print All Shipments =====");

//                center.PrintAllShipments();

//                // i. DeliveryHelper for each shipment
//                Console.WriteLine("\n===== Delivery Helper =====");

//                DeliveryHelper.PrintShipmentDetails(standard);
//                DeliveryHelper.PrintShipmentDetails(express);
//                DeliveryHelper.PrintShipmentDetails(international);
//                DeliveryHelper.PrintShipmentDetails(priority);
//                DeliveryHelper.PrintShipmentDetails(completed);

//                // j. Demonstrate both UpdateWeight methods
//                Console.WriteLine("\n===== Update Weight =====");

//                // Version 1
//                standard.UpdateWeight(10m);

//                // Version 2
//                express.UpdateWeight(10m, 2m);

//                Console.WriteLine("Standard New Weight: " + standard.Weight);
//                Console.WriteLine("Express New Weight: " + express.Weight);

//                // k. Create Shipment Array with Mixed Types
//                Console.WriteLine("\n===== Polymorphism Array =====");

//                Shipment[] shipments =
//                {
//                standard,
//                express,
//                international,
//                priority,
//                completed
//            };

//                foreach (Shipment shipment in shipments)
//                {
//                    shipment.PrintShipment();

//                }

//                // l. Demonstrate Sealed Class
//                Console.WriteLine("\n===== Sealed Class =====");

//                completed.PrintShipment();

//                // CompletedShipment is sealed.
//                // No class can inherit from CompletedShipment.

//                // Demonstrate Sealed Method
//                Console.WriteLine("\n===== Sealed Method =====");

//                priority.GenerateCustomsReport();

//                // GenerateCustomsReport is sealed in
//                // PriorityInternationalShipment.
//                // No further derived class can override this method.

//                Console.WriteLine("\nProgram Finished.");

//                Console.ReadKey();
//            }
//        }
//    }






//            #endregion


















//}
    

