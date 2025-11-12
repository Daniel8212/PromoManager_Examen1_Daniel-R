using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PromoManager.Application.DTOs;
using PromoManager.Application.Mappers;
using PromoManager.Domain.Interfaces;

namespace PromoManager.Application.Handlers
{
    public class GetCouponsQueryHandler
    {
        private readonly ICouponRepository _repo;
        public GetCouponsQueryHandler(ICouponRepository repo) => _repo = repo;

        public async Task<IEnumerable<CouponDto>> Handle()
        {
            var list = await _repo.ListAsync();
            return list.Select(c => c.ToDto());
        }
    }
}
