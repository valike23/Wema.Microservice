using System;

namespace Wema.Microservice.Domain.Entities
{
    public class OtpCode
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string CodeHash { get; set; } = default!; // never store raw OTP
        public DateTime ExpiresAtUtc { get; set; }
        public bool IsUsed { get; set; } = false;
        public int AttemptCount { get; set; } = 0;
        public int MaxAttempts { get; set; } = 5;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
