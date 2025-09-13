using System.Threading.Tasks;

namespace Wema.Microservice.Application.Abstractions
{
    public interface IBankService
    {
        Task<string> GetBanksRawJsonAsync();
    }
}
