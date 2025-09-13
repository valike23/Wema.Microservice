using System.Collections.Generic;
using System.Threading.Tasks;
using Wema.Microservice.Application.DTOs;

namespace Wema.Microservice.Application.Abstractions
{
    public interface ICustomerService
    {
        Task<(bool Ok, string Message)> StartOnboardingAsync(CustomerRegisterRequest req);
        Task<bool> CompleteOnboardingAsync(string phoneNumber); // set IsPhoneVerified = true
        Task<IEnumerable<CustomerResponse>> GetCustomersAsync();
    }
}
