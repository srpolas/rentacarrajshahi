using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using RentACarRajshahi.Application.Interfaces;

namespace RentACarRajshahi.Infrastructure.Services;

public class PaymentGatewayService : IPaymentGatewayService
{
    private readonly ILogger<PaymentGatewayService> _logger;

    public PaymentGatewayService(ILogger<PaymentGatewayService> logger)
    {
        _logger = logger;
    }

    public Task<string> InitiatePaymentAsync(int bookingId, decimal amount, string customerName, string customerEmail, string customerPhone)
    {
        var mockTransactionId = $"TXN-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        _logger.LogInformation("Payment Gateway: Initiated payment for Booking ID {BookingId}. Amount: BDT {Amount}. Transaction ID generated: {TxnId}",
            bookingId, amount, mockTransactionId);

        // In a real integration:
        // 1. Prepare POST payload for SSLCommerz / bKash tokenized payment endpoint.
        // 2. Call gateway API and retrieve checkout url redirect payload.
        // 3. Return the gateway session checkout URL redirect link.
        
        var mockRedirectUrl = $"https://sandbox.sslcommerz.com/gwprocess/v4/index.php?sessionId={Guid.NewGuid()}";
        return Task.FromResult(mockRedirectUrl);
    }

    public Task<bool> VerifyPaymentAsync(string transactionId, decimal amount)
    {
        _logger.LogInformation("Payment Gateway: Verifying transaction status on server-to-server validation callback. TxnId: {TxnId}, Expected Amount: {Amount}",
            transactionId, amount);

        // In a real integration:
        // 1. Send GET request to validation API (e.g. SSLCommerz transaction query API).
        // 2. Verify response status is 'VALID' or 'SUCCESS' and the amount matches.
        
        return Task.FromResult(true);
    }
}
