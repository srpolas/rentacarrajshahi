using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentACarRajshahi.Application.Interfaces;
using RentACarRajshahi.Infrastructure.Persistence;
using RentACarRajshahi.Infrastructure.Services;

namespace RentACarRajshahi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddTransient<ISmsService, SmsService>();
        services.AddTransient<IPaymentGatewayService, PaymentGatewayService>();

        return services;
    }
}
