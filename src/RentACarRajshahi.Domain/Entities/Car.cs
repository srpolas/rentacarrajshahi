using System;
using RentACarRajshahi.Domain.Common;
using RentACarRajshahi.Domain.Enums;

namespace RentACarRajshahi.Domain.Entities;

public class Car : BaseEntity
{
    public string PlateNumber { get; private set; } = null!;
    public string Make { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public int Year { get; private set; }
    public int SeatingCapacity { get; private set; }
    public string FuelType { get; private set; } = null!;
    public string Transmission { get; private set; } = "Automatic";
    public CarStatus Status { get; private set; } = CarStatus.Available;
    public decimal BaseDailyRate { get; private set; }
    public string? ImageUrl { get; private set; }

    // Required by EF Core
    private Car() { }

    public Car(string plateNumber, string make, string model, int year, int seatingCapacity, string fuelType, string transmission, decimal baseDailyRate, string? imageUrl = null)
    {
        PlateNumber = plateNumber;
        Make = make;
        Model = model;
        Year = year;
        SeatingCapacity = seatingCapacity;
        FuelType = fuelType;
        Transmission = transmission;
        BaseDailyRate = baseDailyRate;
        ImageUrl = imageUrl;
    }

    public void UpdateStatus(CarStatus status)
    {
        Status = status;
    }

    public void UpdateDetails(decimal baseDailyRate, string? imageUrl)
    {
        BaseDailyRate = baseDailyRate;
        ImageUrl = imageUrl;
    }
}
