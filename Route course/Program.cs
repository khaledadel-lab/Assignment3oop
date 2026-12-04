using System.Globalization;
using System.Linq.Expressions;
using System.Text;

namespace Route_course
{
    internal partial class Program
    {
        static void Main(string[] args)
        {

            #region Question1
            //a)  What is the difference between Method Overloading and Method Overriding? 

            /* Method Overloading: Having multiple methods in the same class with the same name but different parameters  It happens at compile-time.
               Method Overriding: Redefining a base class method in a derived class with the exact same signature using override keywords It happens at runtime.*/

            //b) Difference between Static Binding and Dynamic Binding:
            /*
             
             Static Binding (Early Binding): The compiler decides which method to call at compile time (used with overloading, static, and non-virtual methods).
             Dynamic Binding (Late Binding): The CLR decides which method to call at runtime based on the actual object type (used with overridden virtual methods).
             */
            #endregion

            #region Question2
            //Q2. Sealed Classes and Methods
            /* a) Purpose of the sealed keyword when applied to a class:
                  It prevents other classes from inheriting from it.

                   b) Difference between a sealed class and a sealed method:
                      Sealed Class: Cannot be inherited at all by any class.
                      Sealed Method: An overridden method in a derived class that prevents further overriding in subclasses while the class itself can still be inherited.

                   c) Can a sealed method be overridden? Why?
                      No Because the sealed keyword explicitly stops the inheritance chain for that specific method locking its implementation for all further derived classes.*/
            #endregion

            #region Question3

            Driver driver = new Driver("Ahmed", "01012345678");

            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.AssignedDriver = driver;

            DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Tahrir St", 10);
            DeliveryAddress addr2 = new DeliveryAddress("Giza", "Dokki St", 5);
            DeliveryAddress addr3 = new DeliveryAddress("Alex", "Smouha", 20);

            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, addr1);
            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr2, 30);
            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, addr3, "Germany", 100);
            
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            center.PrintAllShipments();

            DeliveryHelper.PrintShipmentDetails(s1);
            DeliveryHelper.PrintShipmentDetails(s2);
            DeliveryHelper.PrintShipmentDetails(s3);

            s1.UpdateWeight(5);
            s2.UpdateWeight(4, 1.5m);

            Shipment[] mixedShipments = new Shipment[] { s1, s2, s3 };
            for (int i = 0; i < mixedShipments.Length; i++)
            {
                mixedShipments[i].PrintShipment();
            }

            CompletedShipment completed = new CompletedShipment("SH004", "Books", 2, 50, addr1);
            completed.PrintShipment();

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Documents", 1, 150, addr3, "USA", 200);
            priority.GenerateCustomsReport();
            #endregion
        }
    }
}
