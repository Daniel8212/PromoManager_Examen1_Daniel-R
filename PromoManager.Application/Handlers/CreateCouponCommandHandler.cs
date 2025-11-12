using System;
using System.Linq;
using System.Threading.Tasks;
using PromoManager.Application.DTOs;
using PromoManager.Application.Mappers;
using PromoManager.Application.Requests;
using PromoManager.Domain.Entities;
using PromoManager.Domain.Enums;
using PromoManager.Domain.Interfaces;

namespace PromoManager.Application.Handlers
{
    public class CreateCouponCommandHandler
    {
        private readonly ICouponRepository _repo;
        public CreateCouponCommandHandler(ICouponRepository repo) => _repo = repo;

        public async Task<CouponDto> Handle(CreateCouponRequest request)
        {
            if (!Enum.TryParse<CouponKind>(request.Kind, true, out var kind))
                throw new ArgumentException("Invalid kind. Use PERCENT or FIXED");

            string code = string.IsNullOrWhiteSpace(request.Code)
                ? GenerateRandomCode()
                : request.Code!;

            var coupon = Coupon.Create(code, kind, request.Amount, request.ExpiresAt);
            await _repo.AddAsync(coupon);
            return coupon.ToDto();
        }

        private static string GenerateRandomCode()
        {
            var bytes = new byte[6];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var code = new string(bytes.Select(b => chars[b % chars.Length]).ToArray());
            return code;
        }
    }
}
