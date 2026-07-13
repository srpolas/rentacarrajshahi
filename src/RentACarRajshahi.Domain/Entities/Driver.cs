using System;
using RentACarRajshahi.Domain.Common;
using RentACarRajshahi.Domain.Enums;

namespace RentACarRajshahi.Domain.Entities;

public class Driver : BaseEntity
{
    public string FullName { get; private set; } = null!;
    public string? Email { get; private set; }
    public string PhoneNumber { get; private set; } = null!;
    public string LicenseNumber { get; private set; } = null!;
    public DriverStatus Status { get; private set; } = DriverStatus.Available;
    public decimal BaseDailyRate { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    // Required by EF Core
    private Driver() { }

    public Driver(string fullName, string? email, string phoneNumber, string licenseNumber, decimal baseDailyRate)
    {
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        LicenseNumber = licenseNumber;
        BaseDailyRate = baseDailyRate;
    }

    public void UpdateStatus(DriverStatus status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsActive()
    {
        Status = DriverStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsAvailable()
    {
        Status = DriverStatus.Available;
        UpdatedAt = DateTime.UtcNow;
    }
}
