# Pulse – Audio Call Wallet & Billing API

## 1. Project Overview

Pulse is a mock audio-call application backend built using ASP.NET Core Web API and C#.

The application provides mock OTP authentication, wallet management, call management, and per-minute billing.

The backend is responsible for maintaining wallet balances and calculating call charges.

Media streaming and WebRTC are not implemented. This project focuses on backend API functionality.

## 2. Technologies Used

- C#
- .NET 10
- ASP.NET Core Web API
- Visual Studio 2022
- Postman
- In-memory storage

## 3. Features

- Mock OTP-based login.
- Wallet balance checking.
- Mock wallet top-up.
- Start and end audio calls.
- Per-minute call billing.
- Heartbeat-based billing.
- Duplicate heartbeat protection.
- Automatic call termination when wallet balance reaches zero.
- Prevention of calls when wallet balance is insufficient.

## 4. Test Credentials

| Field | Value |
|---|---|
| Phone Number | +910000000001 |
| Mock OTP | 123456 |
| Listener ID | asha |
| Starting Wallet Balance | ₹0 |

## 5. API Endpoints

### Authentication

**Request OTP**

POST `/api/Auth/otp/request`

Request:
```json
{
  "phone": "+910000000001"
}
```

**Verify OTP**

POST `/api/Auth/otp/verify`

Request:
```json
{
  "phone": "+910000000001",
  "code": "123456"
}
```

### Wallet

**Get Wallet Balance**

GET `/api/Wallet`

**Add Money**

POST `/api/Wallet/topups`

Request:
```json
{
  "amount": 100
}
```

### Calls

**Start Call**

POST `/api/Calls`

Request:
```json
{
  "callerPhone": "+910000000001",
  "listenerId": "asha"
}
```

**Send Heartbeat**

POST `/api/Calls/{id}/heartbeat`

The client should send heartbeat requests approximately every 15 seconds while the call is active.

**End Call**

POST `/api/Calls/{id}/end`

## 6. Billing Logic

- ₹1 is charged when a call starts.
- ₹1 is charged for each additional started minute.
- Partial minutes are charged as full minutes.
- Multiple heartbeats within the same billing minute do not result in duplicate charges.
- The server calculates elapsed time using the call start time.
- The call automatically ends when the wallet balance reaches zero.
- A call cannot start if the wallet has insufficient balance.

### Example

| Call Duration | Total Charge |
|---|---:|
| Call starts | ₹1 |
| 61 seconds | ₹2 |
| 120 seconds | ₹2 |
| 121 seconds | ₹3 |

## 7. How to Run the Project

1. Clone or download the repository.
2. Open `Pulse.Api.sln` in Visual Studio 2022.
3. Build the solution.
4. Run the project using F5.
5. Open Postman.
6. Use the API base URL:

`http://localhost:5074`

7. Test the endpoints listed above.

## 8. Testing

The following scenarios were tested using Postman:

- OTP request with valid phone number.
- OTP verification with correct OTP.
- Rejection of incorrect OTP.
- Wallet top-up.
- Starting a call.
- Per-minute billing.
- Duplicate heartbeat protection.
- Automatic call termination when wallet balance reaches zero.
- Manual call termination without an extra debit.

## 9. Storage

This project currently uses in-memory storage.

Wallet balances and call sessions are reset when the application restarts. No external database is configured.

## 10. Future Improvements

- Database integration using SQL Server.
- Secure authentication using JWT.
- Real payment gateway integration.
- Real-time audio calling using WebRTC.
- Automated client heartbeat handling.
- Persistent wallet and call history.

## 11. Author

Developed as part of the Pulse backend assignment.
