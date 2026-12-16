using System;

public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Extra fee cannot be negative.");
            _extraFee = value;
        }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination,
                           ShipmentStatus status, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination, status)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + ExtraFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine();
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Extra Fee     : " + ExtraFee.ToString("0.##") + " EGP");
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
        return EstimatedCost * 0.08m;
    }
}
