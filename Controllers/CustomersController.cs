using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Wema.Microservice.Application.Abstractions;
using Wema.Microservice.Application.DTOs;

namespace Wema.Microservice.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _svc;
        private readonly IOtpService _otp;

        public CustomersController(ICustomerService svc, IOtpService otp)
        {
            _svc = svc;
            _otp = otp;
        }

        // 1) Start onboarding: receives phone, email, password, stateId, lgaId and sends OTP
        [HttpPost("onboard")]
        public async Task<IActionResult> Onboard([FromBody] CustomerRegisterRequest req)
        {
            var (ok, message) = await _svc.StartOnboardingAsync(req);
            return ok ? Accepted(new { message }) : BadRequest(new { message });
        }

        // 1b) Verify OTP to complete onboarding
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest req)
        {
            var ok = await _otp.VerifyAsync(req.PhoneNumber, req.Otp);
            if (!ok) return BadRequest(new { message = "Invalid or expired OTP." });

            var completed = await _svc.CompleteOnboardingAsync(req.PhoneNumber);
            return completed ? Ok(new { message = "Onboarding completed." }) : NotFound(new { message = "Customer not found." });
        }

        // 2) List all onboarded (verified) customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _svc.GetCustomersAsync();
            return Ok(customers);
        }
    }
}
