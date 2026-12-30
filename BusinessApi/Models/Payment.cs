namespace BusinessApi.Models;

public class Payment
{
    public int Id { get; set; }

    public int ClubId { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";
}