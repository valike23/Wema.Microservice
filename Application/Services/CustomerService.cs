using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Wema.Microservice.Application.Abstractions;
using Wema.Microservice.Application.DTOs;
using Wema.Microservice.Domain.Entities;
using Wema.Microservice.Infrastructure;

namespace Wema.Microservice.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _db;
        private readonly IOtpService _otp;
        private readonly IPasswordHasher<Customer> _hasher;

        public CustomerService(AppDbContext db, IOtpService otp)
        {
            _db = db;
            _otp = otp;
            _hasher = new PasswordHasher<Customer>();
        }

        public async Task<(bool Ok, string Message)> StartOnboardingAsync(CustomerRegisterRequest req)
        {
            // unique checks
            if (await _db.Customers.AnyAsync(x => x.PhoneNumber == req.PhoneNumber))
                return (false, "Phone number already registered.");
            if (await _db.Customers.AnyAsync(x => x.Email == req.Email))
                return (false, "Email already registered.");

            // state/LGA validation
            var lgaValid = await _db.Lgas.AnyAsync(l => l.Id == req.LgaId && l.StateId == req.StateId);
            if (!lgaValid) return (false, "Selected LGA does not belong to the chosen State.");

            var customer = new Customer
            {
                PhoneNumber = req.PhoneNumber.Trim(),
                Email = req.Email.Trim().ToLowerInvariant(),
                PasswordHash = _hasher.HashPassword(new Customer(), req.Password),
                StateId = req.StateId,
                LgaId = req.LgaId,
                IsPhoneVerified = false
            };

            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            var info = await _otp.GenerateAndSendAsync(customer.PhoneNumber);
            return (true, info);
        }

        public async Task<bool> CompleteOnboardingAsync(string phoneNumber)
        {
            var c = await _db.Customers.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
            if (c == null) return false;
            c.IsPhoneVerified = true;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CustomerResponse>> GetCustomersAsync()
        {
            return await _db.Customers
                .Include(x => x.State)
                .Include(x => x.Lga)
                .Where(x => x.IsPhoneVerified)
                .OrderByDescending(x => x.Id)
                .Select(x => new CustomerResponse
                {
                    Id = x.Id,
                    PhoneNumber = x.PhoneNumber,
                    Email = x.Email,
                    State = x.State.Name,
                    Lga = x.Lga.Name,
                    IsPhoneVerified = x.IsPhoneVerified
                })
                .ToListAsync();
        }
    }
}
