using System.Collections.Generic;
using System.Threading.Tasks;
using PromoManager.Domain.Entities;

namespace PromoManager.Domain.Interfaces
{
    // ISP: interfaz de repositorio que contiene operaciones usadas por la aplicación.
    public interface ICouponRepository
    {
        Task AddAsync(Coupon coupon);
        Task<IEnumerable<Coupon>> ListAsync();
        Task<Coupon?> GetByCodeAsync(string code);
        Task UpdateAsync(Coupon coupon);
        Task DeleteByCodeAsync(string code);
    }
}
