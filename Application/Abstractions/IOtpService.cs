using System.Threading.Tasks;

namespace Wema.Microservice.Application.Abstractions
{
    public interface IOtpService
    {
        Task<string> GenerateAndSendAsync(string phoneNumber);
        Task<bool> VerifyAsync(string phoneNumber, string code);
    }
}
