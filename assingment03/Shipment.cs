using System;

public enum ShipmentStatus
{
    Ready,
    OutForDelivery,
    Delivered
}


public abstract class Shipment
{
    private string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;
    private DeliveryAddress _destination;

    public string TrackingCode
    {
        get { return _trackingCode; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = value;
        }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");
            _description = value;
        }
    }

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than zero.");
            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");
            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination
    {
        get { return _destination; }
        set
        {
            if (value == null)
                throw new ArgumentException("Destination cannot be null.");
            _destination = value;
        }
    }

    public ShipmentStatus Status { get; set; }

    protected Shipment(string trackingCode, string description, decimal weight,
                       decimal deliveryFee, DeliveryAddress destination,
                       ShipmentStatus status)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
        Status = status;
    }

    public abstract decimal EstimatedCost { get; }
    public abstract void PrintShipment();

    protected string BuildStatusText()
    {
        switch (Status)
        {
            case ShipmentStatus.Ready:
                return "Shipment " + TrackingCode + " is Ready.";
            case ShipmentStatus.OutForDelivery:
                return "Shipment " + TrackingCode + " is Out for Delivery.";
            default:
                return "Shipment " + TrackingCode + " has been Delivered.";
        }
    }
}
