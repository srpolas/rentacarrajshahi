using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RentACarRajshahi.Application.Interfaces;

namespace RentACarRajshahi.Infrastructure.Services;

public class SmsService : ISmsService
{
    private readonly ILogger<SmsService> _logger;

    public SmsService(ILogger<SmsService> logger)
    {
        _logger = logger;
    }

    public Task SendSmsAsync(string to, string message)
    {
        _logger.LogInformation("SMS Gateway: Sending SMS to {PhoneNumber}. Message: '{Message}'", to, message);
        // Integrate Twilio, Infobip, or bulk SMS API here in production.
        return Task.CompletedTask;
    }

    public Task SendBookingConfirmationAsync(int bookingId)
    {
        _logger.LogInformation("SMS Gateway: Sending Booking Confirmation SMS for Booking ID: {BookingId}", bookingId);
        return Task.CompletedTask;
    }
}
