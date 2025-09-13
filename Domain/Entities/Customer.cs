using System;

namespace Wema.Microservice.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public int StateId { get; set; }
        public int LgaId { get; set; }
        public bool IsPhoneVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public State State { get; set; } = default!;
        public Lga Lga { get; set; } = default!;
    }
}
