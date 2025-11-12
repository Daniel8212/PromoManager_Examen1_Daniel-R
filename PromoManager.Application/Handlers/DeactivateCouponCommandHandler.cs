using System.Threading.Tasks;
using PromoManager.Domain.Interfaces;

namespace PromoManager.Application.Handlers
{
    public class DeactivateCouponCommandHandler
    {
        private readonly ICouponRepository _repo;
        public DeactivateCouponCommandHandler(ICouponRepository repo) => _repo = repo;

        public async Task<(bool success, string? message)> Handle(string code)
        {
            var c = await _repo.GetByCodeAsync(code);
            if (c == null) return (false, "Coupon not found");
            var (changed, message) = c.Deactivate();
            if (changed) await _repo.UpdateAsync(c);
            return (changed, message);
        }
    }
}
