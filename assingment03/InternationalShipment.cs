using System;

public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    private decimal _customsFee;

    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Customs fee cannot be negative.");
            _customsFee = value;
        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination,
                                 ShipmentStatus status, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, status)
    {
        CustomsFee = customsFee;
    }


    public override decimal EstimatedCost
    {
        get { return DeliveryFee + CustomsFee; }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine();
        Console.WriteLine("Tracking Code       : " + TrackingCode);
        Console.WriteLine("Destination Country : " + Destination.Country);
        Console.WriteLine("Estimated Cost      : " + EstimatedCost.ToString("0.##") + " EGP");
        Console.WriteLine();
        Console.WriteLine("==========================================");
    }

    public string GetTrackingStatus()
    {
        return BuildStatusText();
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}
