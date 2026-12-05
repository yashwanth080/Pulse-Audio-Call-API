
using Microsoft.AspNetCore.Mvc;
using Pulse.Api.Models;

namespace Pulse.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private const string TestPhone = "+910000000001";
        private const string MockOtp = "123456";

        // API 1: Request OTP
        [HttpPost("otp/request")]
        public IActionResult RequestOtp(OtpRequest  request)
        {
            if (request.Phone != TestPhone)
            {
                return BadRequest("Invalid phone number");
            }

            return Ok("Mock OTP sent successfully");
        }

        // API 2: Verify OTP
        [HttpPost("otp/verify")]
        public IActionResult VerifyOtp(OtpVerifyRequest request)
        {
            if (request.Phone != TestPhone ||
                request.Code != MockOtp)
            {
                return Unauthorized("Invalid phone number or OTP");
            }

            return Ok(new
            {
                Message = "Login successful",
                Phone = request.Phone,
                Token = "pulse-demo-token"
            });
        }
    }
}
