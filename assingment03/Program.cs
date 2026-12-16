using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Channels;
public interface ITrackable
{
    string GetTrackingStatus();
}

public interface IInsurable
{
    decimal CalculateInsurance();
}

public class DeliveryAddress
{
    private string _city;
    private string _country;

    public string City
    {
        get { return _city; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("City cannot be empty.");
            _city = value;
        }
    }

    public string Country
    {
        get { return _country; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Country cannot be empty.");
            _country = value;
        }
    }

    public DeliveryAddress(string city, string country)
    {
        City = city;
        Country = country;
    }
}

public class DeliveryReport
{
 
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

 
    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine(shipment.CalculateInsurance().ToString("0.00") + " EGP");
    }
}

public class DeliveryCenter
{
    private List<Shipment> _shipments = new List<Shipment>();

    public void AddShipment(Shipment shipment)
    {
        if (shipment == null)
            throw new ArgumentException("Shipment cannot be null.");
        _shipments.Add(shipment);
    }

    public void PrintAllShipments()
    {
        foreach (Shipment s in _shipments)
        {
            s.PrintShipment();   
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (Shipment s in _shipments)
        {
            ITrackable t = s as ITrackable;
            if (t != null)
                Console.WriteLine(t.GetTrackingStatus());
        }
    }
}

// ====================================================================

class Program
{
   public static void Main()
    {
        #region Q1
        /*Q1: Abstraction
        a)  Abstraction is the practice of exposing only the essential features of an object while hiding the internal implementation details.It defines what an object does without forcing the user to know how it does it. For example, you press a button on a remote control without knowing how the circuit inside works.In code, this is done with abstract classes and interfaces.In our project, Shipment declares EstimatedCost and PrintShipment(), and each shipment type decides how to implement them.
        b) Reduces complexity: users of a class only deal with a simple, clear set of members.
        Easier maintenance: the internal implementation can change without breaking the code that uses it.
        Supports extensibility: new types(like a new shipment type) can be added by following the same contract, without changing existing code.
        Promotes reuse and consistency: common structure is defined once in the abstract class or interface.
        It works together with the other pillars: encapsulation, inheritance, and polymorphism.*/
        #endregion
        #region Q2
        /*Q2: Abstract Classes vs.Interfaces
          a) An abstract class is a base class for related types("is-a"). It can have fields, constructors, and implemented methods.An interface is a contract of capabilities("can-do") that only declares members, with no fields or constructors.
          b) Use an interface when you want to add a capability to unrelated classes(like ITrackable), when a class needs multiple behaviors, or when you only need a contract with no shared code.
          c) A class cannot inherit from multiple abstract classes, only one.It can implement multiple interfaces, for example StandardShipment : Shipment, ITrackable, IInsurable.
           */
        #endregion
        
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        StandardShipment standard = new StandardShipment(
            "SH001", "Laptop", 2.5m, 20m,
            new DeliveryAddress("Cairo", "Egypt"),
            ShipmentStatus.Ready);

        ExpressShipment express = new ExpressShipment(
            "SH002", "Documents", 0.5m, 70m,
            new DeliveryAddress("Alexandria", "Egypt"),
            ShipmentStatus.OutForDelivery, 30m);

        InternationalShipment international = new InternationalShipment(
            "SH003", "Electronics", 5m, 200m,
            new DeliveryAddress("Berlin", "Germany"),
            ShipmentStatus.Delivered, 60m);

        DeliveryCenter center = new DeliveryCenter();
        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        Console.WriteLine("==========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==========================================");
        Console.WriteLine();
        center.PrintAllShipments();

        Console.WriteLine("Tracking Status");
        center.PrintTrackingStatuses();
        Console.WriteLine("==========================================");

        DeliveryReport report = new DeliveryReport();
        Console.WriteLine("Insurance");
        Console.Write("Standard Shipment Insurance : ");
        report.PrintInsurance(standard);
        Console.Write("Express Shipment Insurance : ");
        report.PrintInsurance(express);
        Console.Write("International Shipment Insurance : ");
        report.PrintInsurance(international);
        Console.WriteLine("==========================================");

        ITrackable[] trackables = { standard, express, international };
        foreach (ITrackable t in trackables)
        {
            report.PrintShipment(t);
        }

        IInsurable[] insurables = { standard, express, international };
        foreach (IInsurable i in insurables)
        {
            report.PrintInsurance(i);
        }

        Console.WriteLine("==========================================");
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
    }
}
