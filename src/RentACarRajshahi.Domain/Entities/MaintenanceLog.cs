using System;
using RentACarRajshahi.Domain.Common;

namespace RentACarRajshahi.Domain.Entities;

public class MaintenanceLog : BaseEntity
{
    public int CarId { get; private set; }
    public string Description { get; private set; } = null!;
    public decimal Cost { get; private set; }
    public int OdometerReading { get; private set; }
    public DateTime ServiceDate { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation Property
    public virtual Car Car { get; private set; } = null!;

    // Required by EF Core
    private MaintenanceLog() { }

    public MaintenanceLog(int carId, string description, decimal cost, int odometerReading, DateTime serviceDate)
    {
        CarId = carId;
        Description = description;
        Cost = cost;
        OdometerReading = odometerReading;
        ServiceDate = serviceDate;
    }
}
