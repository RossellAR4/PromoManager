using PromoManager.Domain.Entities;

namespace PromoManager.Domain.Repositories;

public interface IReadCouponRepository
{
    Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Coupon>> ListAsync(CancellationToken cancellationToken = default);
}
