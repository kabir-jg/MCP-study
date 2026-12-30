using BusinessApi.DTOs.Payments;

namespace BusinessApi.Services.Interfaces;

public interface IPaymentService
{
    PaymentResponse Create(PaymentRequest paymentRequest);
    
    PaymentResponse? GetById(int id);
}