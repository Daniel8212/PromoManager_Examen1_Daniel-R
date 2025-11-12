using PromoManager.Application.DTOs;
using PromoManager.Domain.Entities;

namespace PromoManager.Application.Mappers
{
    public static class CouponMapper
    {
        public static CouponDto ToDto(this Coupon c) => new CouponDto
        {
            Id = c.Id,
            Code = c.Code,
            Kind = c.Kind.ToString(),
            Amount = c.Amount,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            ExpiresAt = c.ExpiresAt
        };
    }
}
