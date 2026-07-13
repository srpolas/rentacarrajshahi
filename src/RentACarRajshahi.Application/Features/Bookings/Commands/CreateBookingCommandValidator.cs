using System;
using FluentValidation;

namespace RentACarRajshahi.Application.Features.Bookings.Commands;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(v => v.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId must be a valid ID.");

        RuleFor(v => v.CarId)
            .GreaterThan(0).WithMessage("CarId must be a valid ID.");

        RuleFor(v => v.PickupDateTime)
            .NotEmpty().WithMessage("Pickup date and time is required.")
            .Must(BeAValidDate).WithMessage("Pickup date and time must be in the future.");

        RuleFor(v => v.DropoffDateTime)
            .NotEmpty().WithMessage("Dropoff date and time is required.")
            .GreaterThan(v => v.PickupDateTime).WithMessage("Dropoff date must be after the pickup date.");

        RuleFor(v => v.PickupLocation)
            .NotEmpty().WithMessage("Pickup location is required.")
            .MaximumLength(200).WithMessage("Pickup location must not exceed 200 characters.");

        RuleFor(v => v.DropoffLocation)
            .NotEmpty().WithMessage("Dropoff location is required.")
            .MaximumLength(200).WithMessage("Dropoff location must not exceed 200 characters.");
    }

    private bool BeAValidDate(DateTime date)
    {
        return date > DateTime.UtcNow.AddMinutes(-5); // Allow small buffer
    }
}
