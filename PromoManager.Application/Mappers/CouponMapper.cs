using PromoManager.Application.DTOs;
using PromoManager.Domain.Entities;
using PromoManager.Domain.ValueObjects;

namespace PromoManager.Application.Mappers;

public static class CouponMapper
{
    public static CouponDto ToDto(Coupon c)
        => new CouponDto(c.Id, c.Code, c.Kind.ToString(), c.Amount, c.IsActive, c.CreatedAt, c.ExpiresAt);

    public static CouponKind ParseKind(string value)
        => Enum.TryParse<CouponKind>(value, ignoreCase: true, out var k) ? k : throw new ArgumentException("Invalid kind");
}
