namespace PromoManager.Application.Requests;

public sealed class CreateCouponRequest
{
    public string Code { get; init; } = string.Empty;
    public string Kind { get; init; } = "PERCENT"; // or FIXED
    public decimal Amount { get; init; }
    public DateTime? ExpiresAt { get; init; }
}
