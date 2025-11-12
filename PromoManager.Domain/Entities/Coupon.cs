using PromoManager.Domain.ValueObjects;

namespace PromoManager.Domain.Entities;

// Reglas de negocio e invariantes aquí (SRP: esta clase solo gestiona el estado/validaciones del cupón)
public sealed class Coupon
{
    public Guid Id { get; private set; }
    public string Code { get; private set; }
    public CouponKind Kind { get; private set; }
    public decimal Amount { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    // Constructor privado para ORMs / deserialización
    private Coupon() { }

    private Coupon(string code, CouponKind kind, decimal amount, DateTime? expiresAt)
    {
        Id = Guid.NewGuid();
        Code = code;
        Kind = kind;
        Amount = amount;
        ExpiresAt = expiresAt;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;

        ValidateInvariants();
    }

    // Factory method — mantiene SRP (un método para crear con reglas agrupadas)
    public static Coupon Create(string code, CouponKind kind, decimal amount, DateTime? expiresAt)
    {
        var normalizedCode = (code ?? string.Empty).Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(normalizedCode))
            throw new ArgumentException("Code cannot be empty", nameof(code));

        return new Coupon(normalizedCode, kind, amount, expiresAt);
    }

    private void ValidateInvariants()
    {
        if (Amount <= 0) throw new InvalidOperationException("Amount must be greater than zero.");

        if (Kind == CouponKind.PERCENT && Amount > 100)
            throw new InvalidOperationException("Percent coupons cannot have an amount > 100");
    }

    // Deactivate: el dominio decide si ya estaba inactivo y notifica (regla pedida)
    public bool Deactivate()
    {
        if (!IsActive) return false; // ya estaba inactivo
        IsActive = false;
        return true; // indica que se realizó el cambio
    }

    // Validate according to spec: is active and (no expiresAt or expiresAt >= now)
    public (bool IsValid, string? Reason) Validate(DateTime now)
    {
        if (!IsActive) return (false, "Coupon is not active");

        if (ExpiresAt.HasValue && ExpiresAt.Value < now)
            return (false, "Coupon expired");

        return (true, null);
    }

    // For updating (if needed)
    public void SetExpiresAt(DateTime? expiresAt)
    {
        ExpiresAt = expiresAt;
    }
}
