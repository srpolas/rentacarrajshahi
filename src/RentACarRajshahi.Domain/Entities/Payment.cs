using System;
using RentACarRajshahi.Domain.Common;

namespace RentACarRajshahi.Domain.Entities;

public class Payment : BaseEntity
{
    public int BookingId { get; private set; }
    public decimal Amount { get; private set; }
    public string PaymentMethod { get; private set; } = null!; // bKash, Nagad, Card, Cash
    public string TransactionId { get; private set; } = null!;
    public string Status { get; private set; } = "Pending"; // Pending, Completed, Failed, Refunded
    public DateTime? PaymentDateTime { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation Property
    public virtual Booking Booking { get; private set; } = null!;

    // Required by EF Core
    private Payment() { }

    public Payment(int bookingId, decimal amount, string paymentMethod, string transactionId)
    {
        BookingId = bookingId;
        Amount = amount;
        PaymentMethod = paymentMethod;
        TransactionId = transactionId;
    }

    public void Complete(string transactionId)
    {
        TransactionId = transactionId;
        Status = "Completed";
        PaymentDateTime = DateTime.UtcNow;
    }

    public void Fail()
    {
        Status = "Failed";
    }

    public void Refund()
    {
        Status = "Refunded";
    }
}
