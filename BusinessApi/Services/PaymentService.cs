using BusinessApi.DTOs.Payments;
using BusinessApi.Models;
using BusinessApi.Repositories.Interfaces;
using BusinessApi.Services.Interfaces;

namespace BusinessApi.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IClubRepository _clubRepository;

    public PaymentService(IPaymentRepository paymentRepository, IClubRepository clubRepository)
    {
        _paymentRepository = paymentRepository;
        _clubRepository = clubRepository;
    }
    
    public PaymentResponse Create(PaymentRequest paymentRequest)
    {
       var club = _clubRepository.GetById(paymentRequest.ClubId);
       
       if (club is null)
        {
            throw new ArgumentException($"Club with ID {paymentRequest.ClubId} does not exist.");
        }

        if (paymentRequest.Amount <= 0)
        {
            throw new ArgumentException("Payment amount must be greater than zero.");
        }

        var payment = new Payment
        {
            ClubId = paymentRequest.ClubId,
            Amount = paymentRequest.Amount,
            Description = paymentRequest.Description,
            Status = "Pending"
        };

        var createdPayment = _paymentRepository.Create(payment);

        return MapToResponse(createdPayment);
    }

    public PaymentResponse? GetById(int id)
    {
        var payment = _paymentRepository.GetById(id);
        return payment is null ? null : MapToResponse(payment);
    }
    
    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse
        {
            Id = payment.Id,
            ClubId = payment.ClubId,
            Amount = payment.Amount,
            Description = payment.Description,
            Status = payment.Status
        };
    }
}