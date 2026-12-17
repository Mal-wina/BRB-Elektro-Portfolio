
# BRB Elektro AS — Full-Stack Business Web Application

A full-stack web application developed for a Norwegian electrical contractor, BRB Elektro AS.

The application provides a responsive company website, customer inquiry management, automated email notifications and a secure administration portal. It has been developed, tested, security-hardened and deployed using modern software engineering and DevOps practices.

This repository contains a sanitized portfolio version of the production application. Production credentials, confidential documents and customer data are excluded.

## Features

### Public website

- Responsive multi-page website
- Company services, projects and competence pages
- Customer contact form with client-side and server-side validation
- Automated email notifications and customer confirmations
- PostgreSQL-based inquiry storage
- Reusable navigation and footer components

### Administration portal

- Google OAuth 2.0 authentication
- Allowlist-based administrator authorization
- Create, view, update and delete customer inquiries
- Inquiry status and payment management
- Secure session handling and logout

## Technology Stack

| Category | Technologies |
|---|---|
| Frontend | HTML5, CSS3, JavaScript |
| Backend | C#, ASP.NET Core, .NET 10 |
| Database | PostgreSQL, Entity Framework Core, Npgsql |
| Authentication | Google OAuth 2.0, Cookie Authentication |
| Email | MailKit, SMTP |
| Testing | xUnit, Testcontainers |
| Containerization | Docker, Docker Compose |
| CI/CD | GitHub Actions |
| Security Testing | Gitleaks, Semgrep, OWASP ZAP |
| Cloud Infrastructure | Render, Neon |
| Domain and Email | Loopia |


## Screenshots

### Homepage
![Homepage](screenshots/homepage.png)

### Services
![Services](screenshots/services.png)

### About Us
![About Us](screenshots/about-us.jpeg)

### Contact Form
![Contact Form](screenshots/contact-us.jpeg)

### Admin Login
![Admin Login](screenshots/admin-login.jpeg)

### Administration Dashboard
![Administration Dashboard](screenshots/admindashboard.webp)


## Architecture

The application follows a layered architecture with separation between HTTP endpoints, business functionality and database access.

```text
Browser
   |
   v
HTML / CSS / JavaScript
   |
   v
ASP.NET Core REST API
   |
   +-- Authentication & Authorization
   |
   +-- Controllers & DTO Validation
   |
   +-- Email Service --> SMTP
   |
   v
Repository Layer
   |
   v
Entity Framework Core
   |
   v
PostgreSQL
```

### Project Structure

```text
BRBelektro/
├── Controllers/    # API and authentication endpoints
├── Data/           # Entity Framework Core database context
├── DTOs/           # Request and response models
├── Migrations/     # Database schema migrations
├── Models/         # Database entities
├── Protected/      # Authorized administration interface
├── Repository/     # Database access
├── Services/       # Email integration
├── wwwroot/        # Static frontend
└── Program.cs      # Application configuration

BRBelektro.Tests/   # Unit and integration tests
.github/workflows/  # CI and security scanning
Dockerfile          # Container build configuration
compose.yml         # Local containerized environment
```

## Security

Security was a major focus during the production preparation phase.

Implemented measures include:

- Server-side Google OAuth authentication
- Administrator authorization using Google account identifiers
- Secure, HttpOnly authentication cookies
- CSRF protection for administrative operations
- Stored XSS prevention through safe DOM rendering
- Server-side input validation
- Rate limiting on public endpoints
- Content Security Policy (CSP)
- HTTP Strict Transport Security (HSTS)
- Additional HTTP security headers
- Host filtering
- Least-privilege database permissions
- Encrypted, persistent ASP.NET Core Data Protection keys
- Secure secret management
- Non-root Docker container execution

The application was also assessed using OWASP ZAP, with automated secret scanning and static security analysis integrated into the CI pipeline.

## Automated Testing

The project includes **80 automated tests** using xUnit.

Test coverage includes:

- Input and DTO validation
- Authentication and authorization
- CSRF protection
- Rate limiting
- HTTP security headers
- REST API functionality
- Repository operations
- PostgreSQL migrations and CRUD integration

Testcontainers is used to run integration tests against real PostgreSQL instances in disposable Docker containers.

Run the test suite:

```bash
dotnet test
```

Docker must be running for the PostgreSQL integration tests.

## CI/CD and Deployment

The production application uses GitHub Actions and Render for continuous integration and deployment.

```mermaid
flowchart TD
    A[Feature branch] --> B[Pull request]
    B --> C[GitHub Actions]
    C --> D[Build and automated tests]
    C --> E[Gitleaks secret scanning]
    C --> F[Semgrep security analysis]
    D --> G[Successful checks]
    E --> G
    F --> G
    G --> H[Merge to main]
    H --> I[CI verification]
    I --> J[Automatic Render deployment]
```

### Production Infrastructure

- Dockerized ASP.NET Core application hosted on Render
- Managed PostgreSQL database hosted on Neon
- Database migrations managed through Entity Framework Core
- Separate application and database health checks
- Database scale-to-zero configuration to minimize hosting costs
- SMTP email integration through Loopia
- Database backup and recovery procedure using PostgreSQL tools

The public portfolio repository is independent of the production deployment.

## API Endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/contact` | Public, rate limited |
| GET | `/api/inquiry` | Administrator |
| GET | `/api/inquiry/{id}` | Administrator |
| POST | `/api/inquiry` | Administrator |
| PUT | `/api/inquiry/{id}` | Administrator |
| DELETE | `/api/inquiry/{id}` | Administrator |
| GET | `/health` | Database health check |
| GET | `/health/live` | Application liveness check |

Administrative API endpoints require an authenticated and authorized session. State-changing administrative requests require CSRF protection.

## Getting Started

### Requirements

- .NET 10 SDK
- PostgreSQL
- Docker Desktop for containerized development and integration testing
- Entity Framework Core CLI

### Installation

Clone the repository and restore dependencies:

```bash
git clone https://github.com/Mal-wina/BRB-Elektro-Portfolio.git
cd BRB-Elektro-Portfolio
dotnet restore
```

Configure a local PostgreSQL connection using .NET User Secrets.

```bash
dotnet user-secrets set --project BRBelektro/BRBelektro.csproj "ConnectionStrings:DefaultConnection" "YOUR_LOCAL_CONNECTION_STRING"
```

Install the EF Core CLI if necessary:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Apply the database migrations using a database role with migration permissions:

```bash
dotnet ef database update --project BRBelektro/BRBelektro.csproj
```

Configure Google OAuth before starting the application.

```bash
dotnet run --project BRBelektro/BRBelektro.csproj
```

Use the local application URL displayed in the terminal.

### Configuration

Sensitive configuration is managed through .NET User Secrets and environment variables.

| Setting | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection |
| `Authentication:Google:ClientId` | Google OAuth client ID |
| `Authentication:Google:ClientSecret` | Google OAuth client secret |
| `Authorization:AllowedGoogleIds:0` | Authorized administrator identifier |
| `Email:Enabled` | Enable or disable email delivery |

Google OAuth requires a Web application OAuth client with the application's `/signin-google` callback registered as an authorized redirect URI.

Email delivery is optional for local development. When enabled, SMTP credentials must be supplied through environment variables.

Production deployments additionally require Data Protection certificate configuration and environment-specific hosting settings.

No production credentials are included in this repository.

## Contributors

### Malwina Czajka — [@Mal-wina](https://github.com/Mal-wina)

**Frontend Development, Application Security, Testing & DevOps**

- Website design and responsive frontend development
- Service pages and reusable frontend components
- SMTP email integration using MailKit
- Administration portal styling and usability improvements
- Application security hardening
- Refactoring and hardening of authentication and authorization
- Secure cookie configuration and CSRF protection
- Stored XSS prevention and API input validation
- HTTP security headers and Content Security Policy
- Contact form rate limiting and reverse proxy configuration
- Implementation of 80 automated unit and integration tests
- PostgreSQL integration testing with Testcontainers
- Docker and Docker Compose configuration
- GitHub Actions CI/CD pipeline implementation
- Automated secret scanning and static security analysis
- Dynamic security testing using OWASP ZAP
- Cloud deployment and production configuration
- Managed PostgreSQL setup and least-privilege database access
- Encrypted Data Protection key persistence
- Database backup and recovery testing
- Hosting cost optimization and health check configuration
- Custom domain and production email configuration

### Wiktoria Szulik — [@WiktoriaSzu](https://github.com/WiktoriaSzu)

**Backend Development & Administration Features**

- Initial backend REST API implementation
- PostgreSQL database integration
- Entity Framework Core data modelling
- Administration dashboard functionality
- Customer inquiry management
- Initial Google Sign-In implementation

## License

This project was developed for BRB Elektro AS and is shared for portfolio and educational review purposes.

All rights reserved. Unauthorized copying, modification, redistribution or commercial use is prohibited without permission from the relevant rights holders.

Third-party libraries and assets remain subject to their respective licenses.
