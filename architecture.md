# Rent A Car Rajshahi - .NET Core 8 Clean Architecture Outline
## Architectural Design Document
**Author:** Elite Full-Stack Solution Architect  
**Framework Version:** .NET Core 8.0 SDK  
**Architecture Style:** Domain-Driven Design (DDD) & Clean Architecture  

---

## 1. Architectural Overview & Dependency Flow
Clean Architecture separates business rules (domain core) from infrastructure and delivery mechanisms (UI/API). Dependencies flow strictly inwards towards the Domain layer.

```mermaid
graph TD
    API[RentACarRajshahi.WebApi] --> Application[RentACarRajshahi.Application]
    Infrastructure[RentACarRajshahi.Infrastructure] --> Application
    API --> Infrastructure
    Application --> Domain[RentACarRajshahi.Domain]
    
    style Domain fill:#00E676,stroke:#0B0C10,stroke-width:2px,color:#0B0C10
    style Application fill:#EAEAEA,stroke:#0B0C10,stroke-width:1px,color:#0B0C10
    style Infrastructure fill:#EAEAEA,stroke:#0B0C10,stroke-width:1px,color:#0B0C10
    style API fill:#EAEAEA,stroke:#0B0C10,stroke-width:1px,color:#0B0C10
```

---

## 2. Directory & Namespace Structure

```text
RentACarRajshahi/
├── src/
│   ├── RentACarRajshahi.Domain/                # Pure business logic, no external dependencies
│   │   ├── Entities/                           # Domain Models (Car.cs, Customer.cs, Booking.cs, etc.)
│   │   ├── Enums/                              # Status & type definitions (CarStatus, BookingStatus)
│   │   ├── Exceptions/                         # Custom domain exceptions (BookingCollisionException)
│   │   ├── ValueObjects/                       # Immutable object types (Address, DateRange)
│   │   └── Common/                             # BaseEntity.cs, IAggregateRoot.cs
│   │
│   ├── RentACarRajshahi.Application/           # Application logic, DTOs, CQRS Handlers
│   │   ├── Interfaces/                         # Abstractions (IRepository, IApplicationDbContext, ISmsService)
│   │   ├── DTOs/                               # Data Transfer Objects (CarDto, BookingSummaryDto)
│   │   ├── Features/                           # CQRS sliced by Domain Feature (Vertical Slicing)
│   │   │   ├── Cars/                           # Commands (CreateCar), Queries (GetAvailableCars)
│   │   │   ├── Bookings/                       # Commands (CreateBooking, CancelBooking)
│   │   │   └── Payments/                       # Commands (ProcessPaymentCallback)
│   │   ├── Behaviors/                          # MediatR pipeline behaviors (Logging, Validation)
│   │   └── Validators/                         # FluentValidation rules (CreateBookingValidator)
│   │
│   ├── RentACarRajshahi.Infrastructure/        # Data access, integrations, external systems
│   │   ├── Persistence/                        # Entity Framework Core 8 context & configuration
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Configurations/                  # EF Fluent API configuration mappings
│   │   │   └── Migrations/                     # Database schemas
│   │   ├── Services/                           # Implementations of Application Interfaces
│   │   │   ├── SmsService.cs                   # SMS Notification (e.g., Twilio/Infobip)
│   │   │   ├── PdfGenerator.cs                 # Invoice generation via QuestPDF / ironPDF
│   │   │   └── PaymentGatewayService.cs        # SSLCommerz / bKash / Nagad API driver
│   │   └── Common/                             # DateTimeProvider.cs
│   │
│   └── RentACarRajshahi.WebApi/                # Delivery layer, HTTP pipeline, routing
│       ├── Controllers/                        # ApiControllers (CarsController, BookingsController)
│       ├── Middleware/                         # Custom middlewares (GlobalExceptionHandler)
│       ├── Services/                           # CurrentUserService.cs (reads claims from JWT)
│       ├── Program.cs                          # Application boostrapper & DI configuration
│       └── appsettings.json                    # Configuration variables (DB connections, keys)
│
├── tests/                                      # Unit, integration, and functional tests
│   ├── RentACarRajshahi.UnitTests/
│   └── RentACarRajshahi.IntegrationTests/
│
└── RentACarRajshahi.sln                        # Visual Studio / dotnet CLI solution file
```

---

## 3. Implementation Blueprint for Core Contracts

### 3.1. Domain Layer Contract Example: `Booking.cs`
This defines rich behavior, preventing the domain model from becoming anemic.

```csharp
namespace RentACarRajshahi.Domain.Entities;

using RentACarRajshahi.Domain.Common;
using RentACarRajshahi.Domain.Enums;
using RentACarRajshahi.Domain.Exceptions;

public class Booking : BaseEntity
{
    public int CustomerId { get; private set; }
    public int CarId { get; private set; }
    public int? DriverId { get; private set; }
    public DateTime PickupDateTime { get; private set; }
    public DateTime DropoffDateTime { get; private set; }
    public string PickupLocation { get; private set; }
    public string DropoffLocation { get; private set; }
    public BookingStatus Status { get; private set; }
    public decimal BaseRate { get; private set; }
    public decimal DriverRate { get; private set; }
    public decimal AddonFee { get; private set; }
    public decimal TotalAmount { get; private set; }

    // Private constructor for EF Core serialization
    private Booking() { }

    public Booking(
        int customerId, 
        int carId, 
        DateTime pickup, 
        DateTime dropoff, 
        string pickupLoc, 
        string dropoffLoc,
        decimal baseRate,
        decimal driverRate = 0,
        decimal addonFee = 0)
    {
        if (dropoff <= pickup)
            throw new InvalidBookingDatesException("Drop-off must be after pick-up date.");

        CustomerId = customerId;
        CarId = carId;
        PickupDateTime = pickup;
        DropoffDateTime = dropoff;
        PickupLocation = pickupLoc;
        DropoffLocation = dropoffLoc;
        Status = BookingStatus.Pending;
        BaseRate = baseRate;
        DriverRate = driverRate;
        AddonFee = addonFee;
        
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
            throw new DomainException("Booking can only be confirmed if pending.");
        Status = BookingStatus.Confirmed;
    }

    private void CalculateTotal()
    {
        int days = (int)Math.Ceiling((DropoffDateTime - PickupDateTime).TotalDays);
        if (days <= 0) days = 1;

        TotalAmount = ((BaseRate + DriverRate) * days) + AddonFee;
    }
}
```

### 3.2. Application Layer Command Handler Example: `CreateBookingCommand.cs`
Leveraging MediatR and EF Core with a repository abstraction.

```csharp
namespace RentACarRajshahi.Application.Features.Bookings.Commands;

using MediatR;
using RentACarRajshahi.Application.Interfaces;
using RentACarRajshahi.Domain.Entities;
using FluentValidation;

public record CreateBookingCommand(
    int CustomerId,
    int CarId,
    bool IncludeDriver,
    DateTime PickupDateTime,
    DateTime DropoffDateTime,
    string PickupLocation,
    string DropoffLocation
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
        // 1. Validate Car existence and fetch base daily rate
        var car = await _context.Cars.FindAsync(new object[] { request.CarId }, cancellationToken);
        if (car == null || car.Status != Domain.Enums.CarStatus.Available)
            throw new NotFoundException(nameof(Car), request.CarId);

        // 2. Fetch active Driver if requested
        decimal driverRate = 0;
        Driver? assignedDriver = null;
        if (request.IncludeDriver)
        {
            assignedDriver = _context.Drivers.FirstOrDefault(d => d.Status == Domain.Enums.DriverStatus.Available);
            if (assignedDriver == null)
                throw new DomainException("No available drivers found for this booking.");
            driverRate = assignedDriver.BaseDailyRate;
        }

        // 3. Instantiate Entity & calculate rates inside Domain Core
        var booking = new Booking(
            request.CustomerId,
            request.CarId,
            request.PickupDateTime,
            request.DropoffDateTime,
            request.PickupLocation,
            request.DropoffLocation,
            car.BaseDailyRate,
            driverRate
        );

        if (assignedDriver != null)
        {
            booking.AssignDriver(assignedDriver.DriverId, assignedDriver.BaseDailyRate);
            assignedDriver.MarkAsActive(); // Driver status updated to Booked
        }

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Fire Async Notifications
        await _smsService.SendBookingConfirmationAsync(booking.BookingId);

        return booking.BookingId;
    }
}
```

---

## 4. Key Integration Mechanisms

### 4.1. Localized Payments Checkout Flow (bKash/Nagad/SSLCommerz)
Rent A Car Rajshahi handles payments using local payment engines (SSLCommerz gateway).
1. **Initiation:** The customer submits a checkout form. The backend issues a tokenized gateway checkout link via `PaymentGatewayService`.
2. **IPN (Instant Payment Notification):** The payment processor posts dynamic parameters to `/api/v1/payments/ipn`. Nginx routes this to the .NET Web API.
3. **Receipt Validation:** The backend uses secure Server-to-Server callbacks to verify transaction IDs prior to flagging a Booking as `Confirmed`.

### 4.2. Temporal Version Audits (SQL Server 2022)
By marking `Cars` and `Bookings` as `SYSTEM_VERSIONING = ON`, we track state changes transparently.
Querying historic states in EF Core 8 is natively supported:
```csharp
var historicalBooking = await _context.Bookings
    .TemporalAsOf(DateTime.UtcNow.AddMonths(-1))
    .FirstOrDefaultAsync(b => b.BookingId == targetId);
```
This guarantees fully auditable, tamper-resistant historical reporting.
