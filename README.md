# 🚀 Minimal API Authentication with JWT (.NET 8)

Simple and clean authentication API built with **.NET 8 Minimal API**, implementing:

* 🔐 JWT Authentication
* 🔄 Refresh Token
* 🔑 Password Hashing (BCrypt)
* 🧼 Clean Architecture (lightweight)
* 📦 Consistent API Response Wrapper
* ⚠️ Global Exception Handling

## 📁 Project Structure
```
Minimal_API.Auth
│
├── Common
│   ├── ApiResponse.cs
│   ├── ExceptionHandler.cs
│   ├── ExceptionHandlerExtensions.cs
│   └── ResponseWrapper.cs
│
├── Endpoints
│   └── AuthEndpoints.cs
│
├── Models
│   ├── LoginRequest.cs
│   ├── RefreshTokenRequest.cs
│   ├── TokenResponse.cs
│   └── User.cs
│
├── Repositories
│   ├── IUserRepository.cs
│   └── UserRepository.cs
│
├── Security
│   ├── JwtHelper.cs
│   └── PasswordHasher.cs
│
├── Services
│   ├── IAuthService.cs
│   └── AuthService.cs
│
├── appsettings.json
└── Program.cs
```

## ⚙️ Features
### ✅ Authentication

* Login with username & password
* JWT Access Token generation
* Refresh Token support

### 🔐 Security
* Password hashing using BCrypt
* Token-based authentication
* Expirable refresh tokens

### 🧼 Clean Code
* Separation of concerns (Service, Repository, Endpoint)
* Minimal API style (no controller overhead)
* Centralized exception handling

### 📦 Consistent Response Format
All responses follow this structure:

#### ✅ Success
```json
{
  "success": true,
  "message": "Success",
  "data": { ... },
  "errors": null
}
```
#### ❌ Error

```json
{
  "success": false,
  "message": "Error message",
  "data": null,
  "errors": null
}
```

## 🔑 API Endpoints
### 🔐 Login

**POST** `/login`
#### Request
```json
{
  "username": "admin",
  "password": "password"
}
```

#### Response
```json
{
  "success": true,
  "message": "Success",
  "data": {
    "accessToken": "xxx",
    "refreshToken": "xxx"
  }
}
```

## ⚙️ Configuration
Update `appsettings.json`:

```json
{
  "Jwt": {
    "Secret": "your-super-secret-key-min-32-char",
    "Issuer": "your-app",
    "Audience": "your-app",
    "ExpiryMinutes": 60
  }
}
```

## 🧠 Architecture Overview
* **Endpoints** → Handle HTTP requests
* **Services** → Business logic
* **Repositories** → Data access
* **Security** → JWT & hashing
* **Common** → Shared utilities (response, exception, middleware)


## ⚠️ Error Handling
All errors are handled via:

* Custom Exceptions
* Global Exception Middleware

Example:
```csharp
throw new UnauthorizedException("Invalid credentials");
```

## 📌 Notes
* No controllers used (Minimal API approach)
* Designed for scalability & maintainability
* Easy to extend (role, permission, etc.)

## 🚀 Future Improvements

* [ ] Role & Permission (RBAC)
* [ ] Refresh Token Revocation (Logout)
* [ ] Database Integration (EF Core)
* [ ] Logging (Serilog)
* [ ] Rate Limiting

## 👨‍💻 Author
Developed by: **Syamsul Anwar**

Built for learning & production-ready foundation.
