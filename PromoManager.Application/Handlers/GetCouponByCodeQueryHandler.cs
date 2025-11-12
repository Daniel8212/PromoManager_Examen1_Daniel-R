using System.Threading.Tasks;
using PromoManager.Application.DTOs;
using PromoManager.Application.Mappers;
using PromoManager.Domain.Interfaces;

namespace PromoManager.Application.Handlers
{
    public class GetCouponByCodeQueryHandler
    {
        private readonly ICouponRepository _repo;
        public GetCouponByCodeQueryHandler(ICouponRepository repo) => _repo = repo;

        public async Task<CouponDto?> Handle(string code)
        {
            var c = await _repo.GetByCodeAsync(code);
            return c?.ToDto();
        }
    }
}
