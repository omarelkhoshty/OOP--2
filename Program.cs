namespace OOP_Session_2
{
    internal class Program
    {
        #region Question 1
        //==================== Part 01 : Theoretical Questions ====================//

        ////Q01: Answer the following questions:

        ////a) What is the difference between a class and a struct?

        ////Answer:
        ////1- Type:
        ////   - class is a Reference Type: the variable holds a reference (address) to an object stored in the Heap.
        ////   - struct is a Value Type: the variable holds the data itself (usually stored in the Stack, or inline inside the object that contains it).
        ////2- Copying:
        ////   - Copying a class variable copies the reference only, so both variables point to the SAME object
        ////     and a change made through one of them appears through the other.
        ////   - Copying a struct variable copies all the data, so each variable has its own independent copy
        ////     and changing the copy does not affect the original.
        ////3- Inheritance:
        ////   - A class can inherit from another class and can be a parent for other classes.
        ////   - A struct cannot inherit from another struct or class and cannot be inherited (it is sealed),
        ////     it can only implement interfaces.
        ////4- Access Modifiers: a class can use protected / protected internal / private protected members,
        ////   a struct cannot (because nobody can inherit from it).
        ////5- Default value: the default of a class variable is null, the default of a struct variable
        ////   is an object with all fields set to their default values (0, false, null, ...).
        ////6- Memory management: class objects are cleaned by the Garbage Collector,
        ////   struct values are removed automatically when they go out of scope (when they live in the Stack).
        ////7- Usage: class is used for complex objects that have identity and behavior (Shipment, DeliveryCenter),
        ////   struct is used for small, simple values (value objects) like DeliveryAddress, Point, Color.

        ////b) Why are classes more suitable than structs for large applications?

        ////Answer:
        ////1- Classes support Inheritance, so common code is written once in a parent class and reused by the
        ////   child classes, and new types can be added later without rewriting the existing code
        ////   (ex: StandardShipment, ExpressShipment and InternationalShipment all reuse Shipment).
        ////2- Classes support Polymorphism (virtual / override), so one reference of the parent type
        ////   (ex: Shipment[]) can hold objects of all child types and each one behaves in its own way.
        ////3- Performance with large data: passing a class object to a method or storing it in an array copies
        ////   only the reference, while a large struct is copied completely every time, which wastes memory and time.
        ////4- Shared state: many parts of the application can work on the SAME object (ex: the delivery center
        ////   and the user interface see the same shipment), with structs each part would have a separate copy.
        ////5- Better encapsulation and organization: protected members, access modifiers and class relationships
        ////   (inheritance, association, composition, ...) make large systems easier to design and maintain.
        ////6- A class reference can be null, which can represent "no object" (ex: shipment not found).

        //---------------------//

        ////Q02: Consider the following code:
        ////public class Shipment { public string TrackingCode { get; set; } }
        ////public class ExpressShipment : Shipment { public decimal ExtraFee { get; set; } }

        ////a) Which class is the parent class?

        ////Answer:
        ////Shipment is the parent class (also called the Base class or Super class).

        ////b) Which class is the child class?

        ////Answer:
        ////ExpressShipment is the child class (also called the Derived class or Sub class), because it inherits from Shipment
        ////using ( : Shipment ).

        ////c) What members are inherited by ExpressShipment?

        ////Answer:
        ////1- The TrackingCode property (with its get and set) from Shipment,
        ////   so an ExpressShipment object has both TrackingCode (inherited) and ExtraFee (its own member).
        ////2- The public members of System.Object, because every class inherits from Object indirectly:
        ////   ToString(), Equals(), GetHashCode() and GetType().
        ////Note: Constructors are NOT inherited, the child class must have its own constructors
        ////and can call the parent constructor using ( : base(...) ).
        ////Note: private members of the parent exist inside the child object, but the child cannot access them directly.

        ////d) Why is inheritance better than duplicating the same code in multiple classes?

        ////Answer:
        ////1- Code Reuse: the common members are written once in the parent class and every child class gets them.
        ////2- Easier Maintenance: if a common rule changes (ex: TrackingCode validation), we change it in ONE place
        ////   only, instead of changing it in every class and maybe forgetting one of them.
        ////3- Fewer Bugs and Consistency: all child classes follow the same rules and the same behavior.
        ////4- Extensibility: adding a new shipment type only needs a new child class with its extra members.
        ////5- Polymorphism: a parent reference can refer to any child object, so one array or one method
        ////   (ex: Shipment[] in DeliveryCenter) can work with all shipment types together.
        ////6- Clear relationship: it shows the "is-a" relationship (ExpressShipment IS A Shipment),
        ////   which makes the design easier to read and understand.

        //---------------------//

        #endregion

        #region Question 2
        //==================== Part 02 : Practical - Smart Delivery Management System ====================// 

        static void Main(string[] args)
        {
            string centerName = ReadText("Enter Delivery Center Name: ");
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            var standardData = ReadShipmentData();

            StandardShipment standard = new StandardShipment(
                standardData.TrackingCode, standardData.Description, standardData.Weight,
                standardData.DeliveryFee, standardData.Destination);

            Console.WriteLine("\n--- Enter Express Shipment Data ---");
            var expressData = ReadShipmentData(standard.TrackingCode);
            decimal extraFee = ReadDecimal("Extra Fee: ", allowZero: true);

            ExpressShipment express = new ExpressShipment(
                expressData.TrackingCode, expressData.Description, expressData.Weight,
                expressData.DeliveryFee, expressData.Destination, extraFee);


            Console.WriteLine("\n--- Enter International Shipment Data ---");
            var internationalData = ReadShipmentData(standard.TrackingCode, express.TrackingCode);
            string destinationCountry = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ", allowZero: true);

            InternationalShipment international = new InternationalShipment(
                internationalData.TrackingCode, internationalData.Description, internationalData.Weight,
                internationalData.DeliveryFee, internationalData.Destination, destinationCountry, customsFee);

            Shipment[] newShipments = { standard, express, international };

            Console.WriteLine();
            foreach (Shipment shipment in newShipments)
            {
                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment Added Successfully.");
                else
                    Console.WriteLine("Delivery center is full, shipment was not added.");
            }

            center.PrintAllShipments();


            bool searchAgain;
            do
            {
                string searchCode = ReadText("\nEnter Tracking Code to Search: ");
                Shipment? found = center[searchCode];

                if (found != null)
                {
                    Console.WriteLine("\nShipment Found:\n");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("\nShipment not found.");
                }

                searchAgain = AskYesNo("\nDo you want to search for another shipment? (Y/N): ");

            } while (searchAgain);


            string removeCode = ReadText("\nEnter Tracking Code to Remove: ");

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("\nShipment Removed Successfully.");
            else
                Console.WriteLine("\nShipment not found, nothing was removed.");

            center.PrintAllShipments("Remaining Shipments");
        }

        static (string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
            ReadShipmentData(params string[] usedCodes)
        {
            string trackingCode = ReadText("Tracking Code: ");
            while (usedCodes.Contains(trackingCode))
                trackingCode = ReadText("This tracking code is already used, enter another one: ");

            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight (KG): ");
            decimal deliveryFee = ReadDecimal("Delivery Fee (EGP): ");
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int buildingNumber = ReadInt("Building Number: ");

            DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

            return (trackingCode, description, weight, deliveryFee, destination);
        }

        //---------------------//
        // Helper methods to read valid input from the user

        static string ReadText(string message)
        {
            string? input;
            do
            {
                Console.Write(message);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }

        // Returns true for y/Y, false for n/N, and asks again for anything else
        static bool AskYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? answer = Console.ReadLine()?.Trim();

                if (answer == "y" || answer == "Y")
                    return true;
                if (answer == "n" || answer == "N")
                    return false;

                Console.WriteLine("Invalid choice, please enter Y or N.");
            }
        }

        // allowZero = false -> the value must be greater than 0 (Weight, DeliveryFee)
        // allowZero = true  -> the value must be greater than or equal to 0 (ExtraFee, CustomsFee)
        static decimal ReadDecimal(string message, bool allowZero = false)
        {
            decimal value;
            Console.Write(message);
            while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0 || (!allowZero && value == 0))
            {
                if (allowZero)
                    Console.Write("Invalid value, enter a number greater than or equal to 0: ");
                else
                    Console.Write("Invalid value, enter a number greater than 0: ");
            }

            return value;
        }

        static int ReadInt(string message)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
                Console.Write("Invalid value, enter a whole number greater than 0: ");

            return value;
        }
    }

    //---------------------//

    ////DeliveryAddress stays a struct, since it represents a value object (small data with no identity).

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    //---------------------//


    public class Shipment
    {
        private string trackingCode = "N/A";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;
        private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        protected virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", $"{Weight} KG");
            PrintLine("Delivery Fee", $"{DeliveryFee} EGP");
            PrintLine("Destination", Destination.GetFullAddress());
            PrintExtraDetails();
            PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
        }

        protected virtual void PrintExtraDetails()
        {
        }
        protected static void PrintLine(string label, object value)
        {
            Console.WriteLine($"{label,-19} : {value}");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        protected override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }
    }


    public class ExpressShipment : Shipment
    {
        private decimal extraFee = 0;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        protected override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        protected override void PrintExtraDetails()
        {
            PrintLine("Extra Fee", $"{ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee = 0;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        protected override string ShipmentType
        {
            get { return "International Shipment"; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        protected override void PrintExtraDetails()
        {
            PrintLine("Destination Country", DestinationCountry);
            PrintLine("Customs Fee", $"{CustomsFee} EGP");
        }
    }
    public class DeliveryCenter
    {
        private string centerName = "Unknown Center";
        private Shipment?[] shipments = new Shipment?[20];

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }
        public DeliveryCenter()
            : this("Unknown Center")
        {
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    Shipment? current = shipments[i];
                    if (current != null && current.TrackingCode == trackingCode)
                        return current;
                }

                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                Shipment? current = shipments[i];
                if (current != null && current.TrackingCode == trackingCode)
                {

                    for (int j = i; j < shipments.Length - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[shipments.Length - 1] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            PrintAllShipments($"Delivery Center : {CenterName}");
        }

        public void PrintAllShipments(string title)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 40));
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 40));

            int printed = 0;

            for (int i = 0; i < shipments.Length; i++)
            {
                Shipment? shipment = shipments[i];
                if (shipment == null)
                    continue;

                if (printed > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine(new string('-', 40));
                    Console.WriteLine();
                }

                shipment.PrintShipment();
                printed++;
            }

            if (printed == 0)
                Console.WriteLine("No shipments in the delivery center.");
        }
    }
}
#endregion
