using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Wema.Microservice.Application.Abstractions;

namespace Wema.Microservice.Controllers
{
    [ApiController]
    [Route("api/banks")]
    public class BanksController : ControllerBase
    {
        private readonly IBankService _banks;

        public BanksController(IBankService banks) => _banks = banks;

        // 3) Proxy to Wema APIM "Getbanks"
        [HttpGet]
        public async Task<IActionResult> GetBanks()
        {
            var json = await _banks.GetBanksRawJsonAsync();
            return Content(json, "application/json");
        }
    }
}
