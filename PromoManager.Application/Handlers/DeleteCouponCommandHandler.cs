using System.Threading.Tasks;
using PromoManager.Domain.Interfaces;

namespace PromoManager.Application.Handlers
{
    public class DeleteCouponCommandHandler
    {
        private readonly ICouponRepository _repo;
        public DeleteCouponCommandHandler(ICouponRepository repo) => _repo = repo;

        public async Task Handle(string code)
        {
            await _repo.DeleteByCodeAsync(code);
        }
    }
}
