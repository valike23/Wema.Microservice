using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Wema.Microservice.Application.Abstractions;
using Wema.Microservice.Domain.Entities;
using Wema.Microservice.Infrastructure;

namespace Wema.Microservice.Application.Services
{
    public class OtpService : IOtpService
    {
        private readonly AppDbContext _db;
        private readonly ILogger<OtpService> _logger;
        private readonly int _length;
        private readonly int _expiryMinutes;
        private readonly int _maxAttempts;
        private readonly IPasswordHasher<OtpCode> _hasher;

        public OtpService(AppDbContext db, IConfiguration cfg, ILogger<OtpService> logger)
        {
            _db = db;
            _logger = logger;
            _length = cfg.GetValue<int>("Otp:Length", 6);
            _expiryMinutes = cfg.GetValue<int>("Otp:ExpiryMinutes", 10);
            _maxAttempts = cfg.GetValue<int>("Otp:MaxAttempts", 5);
            _hasher = new PasswordHasher<OtpCode>();
        }

        public async Task<string> GenerateAndSendAsync(string phoneNumber)
        {
            // generate numeric OTP
            var otp = RandomNumberGenerator.GetInt32((int)Math.Pow(10, _length - 1), (int)Math.Pow(10, _length)).ToString();

            var record = new OtpCode
            {
                PhoneNumber = phoneNumber,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(_expiryMinutes),
                MaxAttempts = _maxAttempts
            };
            record.CodeHash = _hasher.HashPassword(record, otp);

            _db.Otps.Add(record);
            await _db.SaveChangesAsync();

            // Mock "send" the OTP (log it). In a real impl, call SMS gateway.
            _logger.LogInformation("Mock OTP to {Phone}: {Otp}", phoneNumber, otp);

            // return a masked hint for UX (optional)
            return $"OTP sent to {Mask(phoneNumber)}. Expires in {_expiryMinutes} minutes.";
        }

        public async Task<bool> VerifyAsync(string phoneNumber, string code)
        {
            var now = DateTime.UtcNow;
            var otp = await _db.Otps
                .Where(x => x.PhoneNumber == phoneNumber && !x.IsUsed && x.ExpiresAtUtc >= now)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (otp == null) return false;
            if (otp.AttemptCount >= otp.MaxAttempts) return false;

            otp.AttemptCount++;

            var result = _hasher.VerifyHashedPassword(otp, otp.CodeHash, code);
            if (result == PasswordVerificationResult.Success)
            {
                otp.IsUsed = true;
                await _db.SaveChangesAsync();
                return true;
            }

            await _db.SaveChangesAsync();
            return false;
        }

        private static string Mask(string phone) =>
            phone.Length <= 4 ? "****" : new string('*', phone.Length - 4) + phone[^4..];
    }
}
