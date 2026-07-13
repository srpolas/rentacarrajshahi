using System;
using RentACarRajshahi.Domain.Common;

namespace RentACarRajshahi.Domain.Entities;

public class Customer : BaseEntity
{
    public string FullName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string NIDNumber { get; private set; } = null!;
    public string? Address { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }

    // Required by EF Core
    private Customer() { }

    public Customer(string fullName, string email, string phoneNumber, string passwordHash, string nidNumber, string? address = null)
    {
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        PasswordHash = passwordHash;
        NIDNumber = nidNumber;
        Address = address;
    }

    public void UpdateProfile(string fullName, string phoneNumber, string? address = null)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Address = address;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
