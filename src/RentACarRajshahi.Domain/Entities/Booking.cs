using System;
using RentACarRajshahi.Domain.Common;
using RentACarRajshahi.Domain.Enums;
using RentACarRajshahi.Domain.Exceptions;

namespace RentACarRajshahi.Domain.Entities;

public class Booking : BaseEntity
{
    public int CustomerId { get; private set; }
    public int CarId { get; private set; }
    public int? DriverId { get; private set; }
    public DateTime PickupDateTime { get; private set; }
    public DateTime DropoffDateTime { get; private set; }
    public string PickupLocation { get; private set; } = null!;
    public string DropoffLocation { get; private set; } = null!;
    public BookingStatus Status { get; private set; } = BookingStatus.Pending;
    public decimal BaseRate { get; private set; }
    public decimal DriverRate { get; private set; }
    public decimal AddonFee { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? CouponCode { get; private set; }

    // Navigation Properties
    public virtual Customer Customer { get; private set; } = null!;
    public virtual Car Car { get; private set; } = null!;
    public virtual Driver? Driver { get; private set; }

    // Required by EF Core
    private Booking() { }

    public Booking(
        int customerId,
        int carId,
        DateTime pickupDateTime,
        DateTime dropoffDateTime,
        string pickupLocation,
        string dropoffLocation,
        decimal baseRate,
        decimal driverRate = 0,
        decimal addonFee = 0,
        string? couponCode = null)
    {
        if (dropoffDateTime <= pickupDateTime)
            throw new InvalidBookingDatesException("Drop-off date and time must be after the pick-up date and time.");

        CustomerId = customerId;
        CarId = carId;
        PickupDateTime = pickupDateTime;
        DropoffDateTime = dropoffDateTime;
        PickupLocation = pickupLocation;
        DropoffLocation = dropoffLocation;
        BaseRate = baseRate;
        DriverRate = driverRate;
        AddonFee = addonFee;
        CouponCode = couponCode;

        CalculateTotal();
    }

    public void AssignDriver(int driverId, decimal dailyRate)
    {
        DriverId = driverId;
        DriverRate = dailyRate;
        CalculateTotal();
    }

    public void Confirm()
    {
        if (Status != BookingStatus.Pending)
            throw new DomainException("Booking can only be confirmed if it is in Pending status.");
        Status = BookingStatus.Confirmed;
    }

    public void Activate()
    {
        if (Status != BookingStatus.Confirmed)
            throw new DomainException("Booking can only be activated if it is in Confirmed status.");
        Status = BookingStatus.Active;
    }

    public void Complete()
    {
        if (Status != BookingStatus.Active)
            throw new DomainException("Booking can only be completed if it is in Active status.");
        Status = BookingStatus.Completed;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Completed || Status == BookingStatus.Cancelled)
            throw new DomainException("Booking is already finalized and cannot be cancelled.");
        Status = BookingStatus.Cancelled;
    }

    private void CalculateTotal()
    {
        int days = (int)Math.Ceiling((DropoffDateTime - PickupDateTime).TotalDays);
        if (days <= 0) days = 1;

        TotalAmount = ((BaseRate + DriverRate) * days) + AddonFee;
    }
}
