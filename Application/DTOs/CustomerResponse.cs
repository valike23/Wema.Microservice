namespace Wema.Microservice.Application.DTOs
{
    public class CustomerResponse
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string State { get; set; } = default!;
        public string Lga { get; set; } = default!;
        public bool IsPhoneVerified { get; set; }
    }
}
