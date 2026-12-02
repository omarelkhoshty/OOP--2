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
    }
}
