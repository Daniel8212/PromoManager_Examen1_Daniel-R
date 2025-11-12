using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PromoManager.Domain.Entities;
using PromoManager.Domain.Interfaces;

namespace PromoManager.API.Infrastructure
{
    // SRP: repositorio in-memory solo se encarga de persistencia en memoria.
    public class InMemoryCouponRepository : ICouponRepository
    {
        private readonly ConcurrentDictionary<string, Coupon> _store = new();

        public Task AddAsync(Coupon coupon)
        {
            _store[coupon.Code] = coupon;
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Coupon>> ListAsync()
        {
            var list = _store.Values.OrderByDescending(c => c.CreatedAt).AsEnumerable();
            return Task.FromResult(list);
        }

        public Task<Coupon?> GetByCodeAsync(string code)
        {
            _store.TryGetValue(code.ToUpperInvariant(), out var c);
            return Task.FromResult(c);
        }

        public Task UpdateAsync(Coupon coupon)
        {
            _store[coupon.Code] = coupon;
            return Task.CompletedTask;
        }

        public Task DeleteByCodeAsync(string code)
        {
            _store.TryRemove(code.ToUpperInvariant(), out _);
            return Task.CompletedTask;
        }
    }
}
