using System;

public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(string trackingCode, string description, decimal weight,
                            decimal deliveryFee, DeliveryAddress destination,
                            ShipmentStatus status)
        : base(trackingCode, description, weight, deliveryFee, destination, status)
    {
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 30; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine();
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Estimated Cost: " + EstimatedCost.ToString("0.##") + " EGP");
        Console.WriteLine();
        Console.WriteLine("------------------------------------------");
    }

    public string GetTrackingStatus()
    {
        return BuildStatusText();
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}
