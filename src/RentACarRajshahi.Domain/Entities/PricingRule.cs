using System;
using RentACarRajshahi.Domain.Common;

namespace RentACarRajshahi.Domain.Entities;

public class PricingRule : BaseEntity
{
    public string Name { get; private set; } = null!;
    public decimal RateMultiplier { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Required by EF Core
    private PricingRule() { }

    public PricingRule(string name, decimal rateMultiplier, DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
            throw new ArgumentException("EndDate must be after StartDate.");

        Name = name;
        RateMultiplier = rateMultiplier;
        StartDate = startDate;
        EndDate = endDate;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
