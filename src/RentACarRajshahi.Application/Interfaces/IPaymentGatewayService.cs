using System.Threading.Tasks;

namespace RentACarRajshahi.Application.Interfaces;

public interface IPaymentGatewayService
{
    Task<string> InitiatePaymentAsync(int bookingId, decimal amount, string customerName, string customerEmail, string customerPhone);
    Task<bool> VerifyPaymentAsync(string transactionId, decimal amount);
}
