# Policy Authorization API

A secure ASP.NET Core (.NET 10) Web API demonstrating **JWT Authentication**, 
**Role-Based Authorization**, and **Claims-Based Authorization** using a Policy Management scenario.

This project was developed to demonstrate modern API security concepts and the difference between 
authentication and authorization.

---

## Features

- JWT Bearer Authentication
- Role-Based Authorization
- Claims-Based Authorization
- Authorization Policies
- RESTful API
- ASP.NET Core (.NET 10)
- Postman Tested

---

## Technologies

- ASP.NET Core 10
- C#
- JWT Bearer Authentication
- REST API
- Visual Studio 2026
- Postman

---

## Security

### Authentication

Users authenticate using a username and password. On successful login a JWT token is generated and 
returned to the client.

### Role-Based Authorization

The following roles are implemented:

- Admin
- Underwriter
- User

Example:

```csharp
[Authorize(Roles = "Admin")]
```

Only users with the **Admin** role can access the endpoint.

---

### Claims-Based Authorization

A custom authorization policy is implemented using the `CanViewPolicy` claim.

```csharp
[Authorize(Policy = "CanViewPolicy")]
```

Only users whose JWT contains:

```

CanViewPolicy = true

```

are permitted to view individual policy details.

---

## Why Claims-Based Authorization?

This project demonstrates the difference between **roles** and **claims**.

Two users may both belong to the **Underwriter** role while having different business permissions.

| Username | Role | CanViewPolicy |
|-----------|------|---------------|
| underwriter1 | Underwriter | true |
| underwriter2 | Underwriter | false |

Although both users have the same role, only **underwriter1** can view individual policy details 
because the JWT contains the required claim.

This demonstrates how claims provide fine-grained authorization without creating additional roles.

---

## API Endpoints

| Method | Endpoint | Authorization |
|----------|----------------------------|-----------------------------|
| POST | /api/Auth/login | Anonymous |
| GET | /api/Policies | Authenticated User |
| GET | /api/Policies/{id} | CanViewPolicy Claim |
| POST | /api/Policies | Admin or Underwriter |
| DELETE | /api/Policies/{id} | Admin Only |

---

## Test Users

| Username | Password | Role | CanViewPolicy |
|-----------|----------|-------------|---------------|
| admin | password | Admin | true |
| underwriter1 | password | Underwriter | true |
| underwriter2 | password | Underwriter | false |
| user | password | User | false |

---

## Authentication Flow

1. User logs in using username and password.
2. API validates the credentials.
3. JWT token is generated containing:
   - Username
   - Role
   - CanViewPolicy claim
4. Client sends the JWT using the Bearer token.
5. ASP.NET Core Authentication validates the token.
6. Authorization policies determine access to protected endpoints.

---

## Project Structure

```
Controllers
│
├── AuthController
└── PoliciesController

Models
│
├── LoginRequestDto
├── Policy
└── User

Enums
│
└── UserRoles

Program.cs
```

---

## Running the Project

1. Clone the repository.

2. Open the solution in Visual Studio 2026.

3. Build the solution.

4. Run the API.

5. Use Postman to call:

```

POST /api/Auth/login

```

using one of the test users.

6. Copy the returned JWT token.

7. Call the secured Policy endpoints using:

```

Authorization: Bearer {token}

```

---

## Future Improvements

- ASP.NET Identity
- SQL Server / EF Core user store
- Password hashing
- Refresh Tokens
- Azure Key Vault / GCP Secret Manager
- Swagger JWT Authentication
- Unit Tests
- Role and Claim management from database

---

## Author

**Giftsana Thomas**

Senior .NET Developer

GitHub: https://github.com/Giftsana