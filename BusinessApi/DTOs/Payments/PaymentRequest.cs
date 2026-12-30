namespace BusinessApi.DTOs.Payments;

public class PaymentRequest
{
    public int ClubId { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;
}