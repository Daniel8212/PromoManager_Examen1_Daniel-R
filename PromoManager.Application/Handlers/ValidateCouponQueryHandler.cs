using System;
using System.Threading.Tasks;
using PromoManager.Domain.Interfaces;

namespace PromoManager.Application.Handlers
{
    public class ValidateCouponQueryHandler
    {
        private readonly ICouponRepository _repo;
        public ValidateCouponQueryHandler(ICouponRepository repo) => _repo = repo;

        public async Task<(bool valid, string? reason)> Handle(string code)
        {
            var c = await _repo.GetByCodeAsync(code);
            if (c == null) return (false, "Coupon not found");
            return c.Validate(DateTimeOffset.UtcNow);
        }
    }
}
