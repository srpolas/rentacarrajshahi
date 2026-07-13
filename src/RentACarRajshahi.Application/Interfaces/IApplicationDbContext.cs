using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RentACarRajshahi.Domain.Entities;

namespace RentACarRajshahi.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Car> Cars { get; }
    DbSet<Driver> Drivers { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<Payment> Payments { get; }
    DbSet<MaintenanceLog> MaintenanceLogs { get; }
    DbSet<PricingRule> PricingRules { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
