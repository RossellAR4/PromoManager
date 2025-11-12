using PromoManager.Domain.Entities;
using PromoManager.Domain.Repositories;

namespace PromoManager.Infrastructure.InMemory;

public class InMemoryCouponRepository : IReadCouponRepository, IWriteCouponRepository
{
    private readonly Dictionary<string, Coupon> _store = new(StringComparer.OrdinalIgnoreCase);

    public Task AddAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        _store[coupon.Code] = coupon;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string code, CancellationToken cancellationToken = default)
    {
        _store.Remove(code);
        return Task.CompletedTask;
    }

    public Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(code, out var coupon);
        return Task.FromResult(coupon);
    }

    public Task<IReadOnlyList<Coupon>> ListAsync(CancellationToken cancellationToken = default)
    {
        var list = _store.Values.ToList().AsReadOnly();
        return Task.FromResult((IReadOnlyList<Coupon>)list);
    }

    public Task UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        _store[coupon.Code] = coupon;
        return Task.CompletedTask;
    }
}
