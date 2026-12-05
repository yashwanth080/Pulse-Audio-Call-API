
using System;
using System.Collections.Generic;
using System.Linq;
using Pulse.Api.Models;

namespace Pulse.Api.Services
{
    public class CallService
    {
        private readonly WalletService _walletService;
        private readonly List<CallSession> _calls = new List<CallSession>();
        private readonly object _lock = new object();
        private int _nextCallId = 1;

        public CallService(WalletService walletService)
        {
            _walletService = walletService;
        }

        public (CallSession? Call, string Message) StartCall(
            string callerPhone, string listenerId)
        {
            lock (_lock)
            {
                bool existingCall = _calls.Any(c =>
                    c.CallerPhone == callerPhone && c.IsActive);

                if (existingCall)
                {
                    return (null, "Caller already has an active call");
                }

                if (!_walletService.DeductMoney(1))
                {
                    return (null, "Insufficient wallet balance");
                }

                var call = new CallSession
                {
                    Id = _nextCallId++,
                    CallerPhone = callerPhone,
                    ListenerId = listenerId,
                    StartTime = DateTime.UtcNow,
                    LastBilledMinute = 1,
                    IsActive = true
                };

                _calls.Add(call);

                // End the call if the starting charge uses the entire balance.
                if (_walletService.Balance <= 0)
                {
                    call.IsActive = false;
                    call.EndTime = DateTime.UtcNow;

                    return (call, "Call ended because wallet balance is zero");
                }

                return (call, "Call started successfully");
            }
        }

        public (CallSession? Call, string Message) Heartbeat(int callId)
        {
            lock (_lock)
            {
                var call = _calls.FirstOrDefault(c => c.Id == callId);

                if (call == null || !call.IsActive)
                {
                    return (null, "Call is not active");
                }

                double elapsedSeconds =
                    (DateTime.UtcNow - call.StartTime).TotalSeconds;

                int requiredMinute = Math.Max(
                    1, (int)Math.Ceiling(elapsedSeconds / 60.0));

                int additionalMinutes =
                    requiredMinute - call.LastBilledMinute;

                if (additionalMinutes > 0)
                {
                    decimal balance = _walletService.Balance;

                    int affordableMinutes = (int)Math.Min(
                        additionalMinutes,
                        Math.Floor(balance)
                    );

                    if (affordableMinutes > 0)
                    {
                        _walletService.DeductMoney(affordableMinutes);
                        call.LastBilledMinute += affordableMinutes;
                    }

                    // Automatically end the call when balance reaches zero.
                    if (_walletService.Balance <= 0)
                    {
                        call.IsActive = false;
                        call.EndTime = DateTime.UtcNow;

                        return (call,
                            "Call ended because wallet balance is zero");
                    }

                    // End the call if the wallet cannot pay for the next minute.
                    if (call.LastBilledMinute < requiredMinute)
                    {
                        call.IsActive = false;
                        call.EndTime = DateTime.UtcNow;

                        return (call,
                            "Call ended due to insufficient balance");
                    }
                }

                return (call, "Heartbeat successful");
            }
        }

        public (CallSession? Call, string Message) EndCall(int callId)
        {
            lock (_lock)
            {
                var call = _calls.FirstOrDefault(c => c.Id == callId);

                if (call == null || !call.IsActive)
                {
                    return (null, "Call is not active");
                }

                call.IsActive = false;
                call.EndTime = DateTime.UtcNow;

                return (call, "Call ended successfully");
            }
        }

        public CallSession? GetCall(int callId)
        {
            lock (_lock)
            {
                return _calls.FirstOrDefault(c => c.Id == callId);
            }
        }
    }
}
