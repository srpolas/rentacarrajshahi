using System;

namespace RentACarRajshahi.Domain.Exceptions;

public class InvalidBookingDatesException : DomainException
{
    public InvalidBookingDatesException(string message) : base(message)
    {
    }
}
