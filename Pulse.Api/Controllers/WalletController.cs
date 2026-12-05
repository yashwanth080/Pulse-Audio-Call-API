
using Microsoft.AspNetCore.Mvc;
using Pulse.Api.Services;

namespace Pulse.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly WalletService _walletService;

        public WalletController(WalletService walletService)
        {
            _walletService = walletService;
        }

        // GET: api/Wallet
        [HttpGet]
        public IActionResult GetBalance()
        {
            return Ok(new
            {
                balance = _walletService.Balance
            });
        }

        // POST: api/Wallet/topups
        [HttpPost("topups")]
        public IActionResult TopUp([FromBody] TopUpRequest request)
        {
            if (request == null || request.Amount <= 0)
            {
                return BadRequest("Amount must be greater than zero");
            }

            _walletService.AddMoney(request.Amount);

            return Ok(new
            {
                message = "Wallet topped up successfully",
                balance = _walletService.Balance
            });
        }
    }

    // Request model for wallet top-up
    public class TopUpRequest
    {
        public decimal Amount { get; set; }
    }
}
