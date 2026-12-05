
namespace Pulse.Api.Models
{
    public class OtpVerifyRequest
    {
        public string Phone { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
    }
}
