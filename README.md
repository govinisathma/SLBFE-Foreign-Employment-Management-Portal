# SLBFE Foreign Employment Management Portal
![Academic Project](https://img.shields.io/badge/Project-Academic%20Project-blue)
![Domain](https://img.shields.io/badge/Domain-Web%20Application%20%26%20Web%20Services-green)
![Project Type](https://img.shields.io/badge/Type-Full--Stack%20Development-orange)
![Status](https://img.shields.io/badge/Status-Completed-success)

## Tech Stack
### Backend
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
### Frontend
![Razor Pages](https://img.shields.io/badge/Razor%20Pages-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![HTML5](https://img.shields.io/badge/HTML5-E34F26?style=for-the-badge&logo=html5&logoColor=white)
![CSS3](https://img.shields.io/badge/CSS3-1572B6?style=for-the-badge&logo=css3&logoColor=white)
![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)
### Database
![Microsoft SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
### API and Authentication
![REST API](https://img.shields.io/badge/RESTful%20API-009688?style=for-the-badge)
![JSON](https://img.shields.io/badge/JSON-000000?style=for-the-badge&logo=json&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![OpenAPI](https://img.shields.io/badge/OpenAPI-6BA539?style=for-the-badge&logo=openapiinitiative&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
## Project Overview
A decoupled web system designed for the Sri Lanka Bureau of Foreign Employment (SLBFE) that replaces a legacy web architecture scenario with a RESTful API and a separate consumer web application.
## Key Features
- Job seekers: manage profiles, location, emergency contacts, qualifications and documents
- Internal officers: verify accounts, review documents, search by National ID and deactivate accounts
- Administrators: approve internal and foreign officers
- Foreign officers: search verified candidates by qualification
##  System Architecture
Figure 1 presents the overall architecture of the system.

The solution consists of three projects, each responsible for a distinct part of the application:

| Project | Responsibility |
|---|---|
| `SLBFE_API` | Handles business logic, security, API endpoints, and data access. |
| `SLBFE_Client` | Razor Pages-based client application that consumes the RESTful API. |
| `SLBFE.Shared` | Contains shared Data Transfer Objects (DTOs) and enumerations used by both applications. |

The backend follows a **monolithic architecture**, organized into controllers, services, and data access components using Entity Framework Core and Microsoft SQL Server.

## Security Design

The application implements several security mechanisms to protect user accounts, API endpoints, and uploaded files.

### Authentication and Authorization

- **JWT Authentication:** Uses JSON Web Tokens to authenticate users.
- **Role-Based Authorization:** Restricts access to application resources based on user roles.
- **Password Hashing:** Uses ASP.NET Core `PasswordHasher` to securely hash user passwords.
- **HTTP-Only Cookies:** Stores authentication tokens in HTTP-only cookies on the client application to prevent direct JavaScript access.
- **Anti-Forgery Protection:** Applies anti-forgery tokens to selected sensitive operations to mitigate Cross-Site Request Forgery (CSRF) attacks.
- **File Upload Validation:** Validates uploaded file types and enforces a maximum file size of 5 MB.

## Engineering Decisions

The following engineering decisions were made to improve maintainability, data integrity, and application performance.

- **Shared Contracts:** Centralizes DTOs and enumerations in `SLBFE.Shared` to maintain consistency between the client application and the API and reduce serialization mismatches.
- **Soft Deletion:** Preserves records instead of permanently deleting them, allowing historical data to be retained for auditing and potential reactivation.
- **Pagination:** Limits the number of records retrieved per request, improving performance when handling large verification queues.
- **Entity Framework Core:** Maps C# objects to SQL Server tables, simplifying database operations and reducing the need for hand-written SQL queries.
- **JWT Authentication:** Carries user claims, including roles, enabling the API to authenticate requests and enforce role-based authorization without maintaining server-side authentication sessions.

## Security

The application implements multiple security mechanisms to protect user accounts, restrict access to application resources, and validate user-submitted data.

### Authentication and Authorization

- **JWT Authentication:** Uses JSON Web Tokens (JWT) to authenticate users and carry claims required for authorization.
- **Role-Based Authorization:** Restricts access to API endpoints and application resources based on assigned user roles.
- **HTTP-Only Cookie Storage:** Stores authentication tokens in HTTP-only cookies on the client application, preventing direct access through client-side JavaScript.
- **Password Hashing:** Uses ASP.NET Core `PasswordHasher` to securely hash user passwords before storing them.

### Application Security Measures

- **Anti-Forgery Protection:** Uses anti-forgery tokens on selected sensitive operations to mitigate Cross-Site Request Forgery (CSRF) attacks.
- **File Upload Validation:** Validates uploaded file types and enforces a maximum file size of 5 MB to reduce the risk of malicious or excessively large file uploads.

## Engineering Decisions

- **Decoupling:** client and API are separate applications exchanging JSON.
- **Soft deletion:** deactivation preserves records for audit and possible reactivation.
- **Pagination:** verification queues are returned in manageable pages.

## API Documentation and Testing

Endpoints are documented with Swagger/OpenAPI and were tested manually through Swagger UI, with database state checks.

![Swagger UI](docs/images/swagger.png)

## Screenshots

| Job Seeker Profile | Admin Dashboard |
|---|---|
| ![Profile](docs/images/profile.png) | ![Dashboard](docs/images/admin-dashboard.png) |

**Document Approval**

![Document approval](docs/images/document-approval.png)

## Core API Endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/auth/register` | Register a user |
| POST | `/api/auth/login` | Authenticate and issue a JWT |
| PATCH | `/api/users/me/info` | Update a job seeker profile |
| POST | `/api/me/documents` | Upload a document |
| PATCH | `/api/documents/{id}` | Approve or reject a document |
| GET | `/api/foreign/jobseekers/search` | Search candidates |

## Learning Outcomes

This project developed practical experience in designing resource-based APIs, separating client and server responsibilities, modelling role-based workflows and protecting personal data. Reviewing its limitations also highlighted the importance of consistent authorization policies and automated testing when building systems that handle sensitive information.

## Getting Started

**Prerequisites:** .NET SDK, SQL Server and EF Core CLI tools.

1. Clone the repository.
2. Configure the database connection string and JWT settings for `SLBFE_API`.
3. Apply migrations: `dotnet ef database update --project SLBFE_API`
4. Start `SLBFE_API`, then `SLBFE_Client`, using `dotnet run --project <name>`.

## Limitations and Future Work

- Add automated unit and integration tests.
- Enforce verification and administrator policies consistently across protected endpoints.
- Document and test the complaint management workflow.
- Introduce cloud document storage and a CI/CD pipeline.
