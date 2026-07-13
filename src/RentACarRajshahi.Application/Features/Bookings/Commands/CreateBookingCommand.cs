using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RentACarRajshahi.Application.Interfaces;
using RentACarRajshahi.Application.Exceptions;
using RentACarRajshahi.Domain.Entities;
using RentACarRajshahi.Domain.Enums;
using RentACarRajshahi.Domain.Exceptions;

namespace RentACarRajshahi.Application.Features.Bookings.Commands;

public record CreateBookingCommand(
    int CustomerId,
    int CarId,
    bool IncludeDriver,
    DateTime PickupDateTime,
    DateTime DropoffDateTime,
    string PickupLocation,
    string DropoffLocation,
    string? CouponCode = null
) : IRequest<int>;

public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly ISmsService _smsService;

    public CreateBookingCommandHandler(IApplicationDbContext context, ISmsService smsService)
    {
        _context = context;
        _smsService = smsService;
    }

    public async Task<int> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate Customer
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (customer == null)
            throw new NotFoundException(nameof(Customer), request.CustomerId);

        if (!customer.IsActive)
            throw new DomainException("Customer account is currently inactive.");

        // 2. Validate Car existence and fetch base daily rate
        var car = await _context.Cars
            .FirstOrDefaultAsync(c => c.Id == request.CarId, cancellationToken);
        if (car == null)
            throw new NotFoundException(nameof(Car), request.CarId);

        if (car.Status != CarStatus.Available)
            throw new DomainException($"Selected car is not available. Current status: {car.Status}");

        // 3. Fetch active Driver if requested
        decimal driverRate = 0;
        Driver? assignedDriver = null;
        if (request.IncludeDriver)
        {
            assignedDriver = await _context.Drivers
                .FirstOrDefaultAsync(d => d.Status == DriverStatus.Available, cancellationToken);
            
            if (assignedDriver == null)
                throw new DomainException("No available drivers found for the requested period.");
            
            driverRate = assignedDriver.BaseDailyRate;
        }

        // 4. Instantiate Entity & calculate rates inside Domain Core
        var booking = new Booking(
            request.CustomerId,
            request.CarId,
            request.PickupDateTime,
            request.DropoffDateTime,
            request.PickupLocation,
            request.DropoffLocation,
            car.BaseDailyRate,
            driverRate,
            addonFee: 0, // In production, add-on options can be mapped here
            couponCode: request.CouponCode
        );

        if (assignedDriver != null)
        {
            booking.AssignDriver(assignedDriver.Id, assignedDriver.BaseDailyRate);
            assignedDriver.MarkAsActive(); // Update driver status to booked
        }

        // Update car status to Booked
        car.UpdateStatus(CarStatus.Booked);

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync(cancellationToken);

        // 5. Fire Async Notifications (simulate SMS dispatch)
        await _smsService.SendBookingConfirmationAsync(booking.Id);

        return booking.Id;
    }
}
