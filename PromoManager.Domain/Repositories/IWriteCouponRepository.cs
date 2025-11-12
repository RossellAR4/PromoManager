using PromoManager.Domain.Entities;

namespace PromoManager.Domain.Repositories;

public interface IWriteCouponRepository
{
    Task AddAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task DeleteAsync(string code, CancellationToken cancellationToken = default);
}
