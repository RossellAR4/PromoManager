using PromoManager.Domain.Entities;
using PromoManager.Domain.Repositories;
using PromoManager.Application.DTOs;
using PromoManager.Application.Requests;
using PromoManager.Application.Mappers;
using PromoManager.Domain.ValueObjects;

namespace PromoManager.Application.Services;

public class CouponAppService
{
    private readonly IReadCouponRepository _reader;
    private readonly IWriteCouponRepository _writer;

    public CouponAppService(IReadCouponRepository reader, IWriteCouponRepository writer)
    {
        _reader = reader;
        _writer = writer;
    }

    // Crear cupón
    public async Task<CouponDto> CreateAsync(CreateCouponRequest req, CancellationToken cancellationToken = default)
    {
        var kind = CouponMapper.ParseKind(req.Kind);

        // Reglas de validación por tipo (SRP: mantengo las reglas en dominio y aquí convierto/valido entradas)
        if (kind == CouponKind.PERCENT && req.Amount > 100)
            throw new ArgumentException("Percent coupons cannot exceed 100");

        var coupon = Coupon.Create(req.Code, kind, req.Amount, req.ExpiresAt);

        await _writer.AddAsync(coupon, cancellationToken);

        return CouponMapper.ToDto(coupon);
    }

    // Listar
    public async Task<IReadOnlyList<CouponDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var list = await _reader.ListAsync(cancellationToken);
        return list.Select(CouponMapper.ToDto).ToList();
    }

    // Obtener por código
    public async Task<CouponDto?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var c = await _reader.GetByCodeAsync(code, cancellationToken);
        return c is null ? null : CouponMapper.ToDto(c);
    }

    // Desactivar
    public async Task<(bool Deactivated, string? Reason)> DeactivateAsync(string code, CancellationToken cancellationToken = default)
    {
        var c = await _reader.GetByCodeAsync(code, cancellationToken);
        if (c is null) return (false, "Coupon not found");

        var changed = c.Deactivate();
        if (!changed) return (false, "Coupon already inactive");

        await _writer.UpdateAsync(c, cancellationToken);
        return (true, null);
    }

    // Eliminar
    public async Task<bool> DeleteAsync(string code, CancellationToken cancellationToken = default)
    {
        var existing = await _reader.GetByCodeAsync(code, cancellationToken);
        if (existing is null) return false;
        await _writer.DeleteAsync(code, cancellationToken);
        return true;
    }

    // Validar cupón
    public async Task<(bool Valid, string? Reason)> ValidateAsync(string code, DateTime now, CancellationToken cancellationToken = default)
    {
        var c = await _reader.GetByCodeAsync(code, cancellationToken);
        if (c is null) return (false, "Coupon not found");

        return c.Validate(now);
    }
}
