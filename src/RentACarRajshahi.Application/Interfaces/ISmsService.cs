using System.Threading.Tasks;

namespace RentACarRajshahi.Application.Interfaces;

public interface ISmsService
{
    Task SendSmsAsync(string to, string message);
    Task SendBookingConfirmationAsync(int bookingId);
}
