# Pulse API – Implementation Notes

## 1. Architecture

The project is developed using ASP.NET Core Web API with C#.

The application is organized into:
- Controllers – Handle HTTP requests and responses.
- Services – Implement wallet and call billing logic.
- Models – Represent request data and call sessions.

## 2. Authentication

- Mock OTP authentication is implemented.
- Test phone number: +910000000001.
- Test OTP: 123456.
- A mock token is returned after successful verification.
- This is a demo authentication flow, not production-grade security.

## 3. Wallet Management

- The initial wallet balance is ₹0.
- Users can add mock money through the top-up API.
- Wallet balance is maintained on the server.
- Calls cannot start if the wallet cannot pay the initial ₹1 charge.

## 4. Call Billing

- Starting a call costs ₹1.
- Each additional started minute costs ₹1.
- Billing is calculated using server-side elapsed time.
- Heartbeats do not independently trigger repeated charges within the same billing minute.
- If the wallet balance reaches zero after a charge, the call is automatically ended.
- The call is also ended if the wallet cannot pay for the next started minute.

## 5. Heartbeat Handling

- The heartbeat endpoint is implemented.
- It checks elapsed call duration and calculates any additional billing.
- Repeated heartbeat requests within the same billing minute do not cause duplicate charges.
- The API supports heartbeat requests, but an automated client sending them every 15 seconds has not been implemented.

## 6. Storage

- Wallet and call data are stored in memory.
- Data is reset whenever the API application restarts.
- No external database is currently configured.

## 7. Testing

The APIs were manually tested using Postman.

Test scenarios include:
- OTP request and verification.
- Invalid OTP rejection.
- Wallet top-up.
- Call start and manual end.
- Per-minute billing.
- Duplicate heartbeat protection.
- Automatic call termination at zero wallet balance.

## 8. Limitations

- No real audio streaming or WebRTC integration.
- No real payment gateway.
- No database persistence.
- Mock OTP and token are used for demonstration.
- Heartbeats are triggered manually through Postman rather than an automated client.

## 9. Future Enhancements

- SQL Server database integration.
- Secure JWT authentication.
- Real payment integration.
- Automated client heartbeat mechanism.
- Real-time audio calling.
