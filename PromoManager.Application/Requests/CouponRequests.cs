using System;

namespace PromoManager.Application.Requests
{
    public class CreateCouponRequest
    {
        public string Kind { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
        public string? Code { get; set; }
    }
}
