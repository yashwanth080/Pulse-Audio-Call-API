
namespace Pulse.Api.Models
{
    public class CallSession
    {
        public int Id { get; set; }

        public string CallerPhone { get; set; } = "";

        public string ListenerId { get; set; } = "asha";

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public int LastBilledMinute { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }
}
