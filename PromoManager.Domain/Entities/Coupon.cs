using System;
using PromoManager.Domain.Enums;

namespace PromoManager.Domain.Entities
{
    // SRP: Esta clase solo contiene la lógica de la entidad Coupon
    public class Coupon
    {
        public Guid Id { get; private set; }
        public string Code { get; private set; } = null!;
        public CouponKind Kind { get; private set; }
        public decimal Amount { get; private set; }
        public bool IsActive { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset? ExpiresAt { get; private set; }

        private Coupon() { }

        public static Coupon Create(string code, CouponKind kind, decimal amount, DateTimeOffset? expiresAt = null)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Code required.", nameof(code));

            if (kind == CouponKind.PERCENT)
            {
                if (amount <= 0m || amount > 100m)
                    throw new ArgumentException("Percent amount must be >0 and <=100.");
            }
            else
            {
                if (amount <= 0m)
                    throw new ArgumentException("Fixed amount must be >0.");
            }

            return new Coupon
            {
                Id = Guid.NewGuid(),
                Code = code.ToUpperInvariant(),
                Kind = kind,
                Amount = decimal.Round(amount, 2),
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                ExpiresAt = expiresAt
            };
        }

        public (bool changed, string? message) Deactivate()
        {
            if (!IsActive) return (false, "Coupon already inactive.");
            IsActive = false;
            return (true, null);
        }

        public (bool valid, string? reason) Validate(DateTimeOffset now)
        {
            if (!IsActive) return (false, "Coupon is inactive.");
            if (ExpiresAt.HasValue && ExpiresAt.Value < now) return (false, "Coupon expired.");
            return (true, null);
        }
    }
}
