
using Microsoft.AspNetCore.Mvc;
using Pulse.Api.Services;

namespace Pulse.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CallsController : ControllerBase
    {
        private readonly CallService _callService;
        private readonly WalletService _walletService;

        public CallsController(
            CallService callService,
            WalletService walletService)
        {
            _callService = callService;
            _walletService = walletService;
        }

        // Start a call
        [HttpPost]
        public IActionResult StartCall([FromBody] StartCallRequest request)
        {
            var result = _callService.StartCall(
                request.CallerPhone,
                request.ListenerId
            );

            if (result.Call == null)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                callId = result.Call.Id,
                listenerId = result.Call.ListenerId,
                balance = _walletService.Balance
            });
        }

        // Heartbeat
        [HttpPost("{id}/heartbeat")]
        public IActionResult Heartbeat(int id)
        {
            var result = _callService.Heartbeat(id);

            if (result.Call == null)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                callId = result.Call.Id,
                isActive = result.Call.IsActive,
                balance = _walletService.Balance,
                elapsedSeconds = (DateTime.UtcNow -
                    result.Call.StartTime).TotalSeconds
            });
        }

        // End a call
        [HttpPost("{id}/end")]
        public IActionResult EndCall(int id)
        {
            var result = _callService.EndCall(id);

            if (result.Call == null)
            {
                return BadRequest(new
                {
                    message = result.Message
                });
            }

            return Ok(new
            {
                message = result.Message,
                callId = result.Call.Id,
                isActive = result.Call.IsActive,
                balance = _walletService.Balance
            });
        }
    }

    public class StartCallRequest
    {
        public string CallerPhone { get; set; } = "";
        public string ListenerId { get; set; } = "asha";
    }
}
