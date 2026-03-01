# Clean Architecture - TaxCalculator

A .NET 10 Web API built as a reference implementation of **Clean Architecture**, demonstrating layer separation, CQRS with MediatR, and domain-driven design patterns.

## Architecture

The solution is organized into four layers with strict dependency rules enforced by architecture tests:

```
src/
├── TaxCalculator.Domain
├── TaxCalculator.Application
├── TaxCalculator.Infrastructure
└── TaxCalculator.API

tests/
├── TaxCalculator.Domain.Tests
├── TaxCalculator.Application.Tests
└── TaxCalculator.Architecture.Tests
```

Each layer exposes a `DependencyInjection.cs` extension method and owns its registration the API project acts only as the composition root.

## Key Patterns

**CQRS:** MediatR commands and queries live in Application/TaxRules

**Pipeline behaviors:** ValidationBehavior and LoggingBehavior wired into MediatR pipeline

**Validation:** FluentValidation, auto registered from assembly, triggered by pipeline

**Repository:** Interface in Domain, InMemoryCountryTaxRuleRepository in Infrastructure

**Value Objects:** CountryCode, TaxBracket immutable records with built-in validation

**Guard Class:**  Centralized Guard class in Domain throws DomainException on violation

**Exception Handling** Global middleware maps domain/app exceptions to consistent HTTP responses

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker (optional)

### Run locally

This project can be run at localhost.

```bash
dotnet run --project src/TaxCalculator.API
```

Swagger UI is available at `http://localhost:5229`.

### Run with Docker

```bash
docker compose up
```

API will be available at `http://localhost:8080`

### Run tests

```bash
dotnet test
```

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/tax/rules` | Configure tax rules for a country |
| `GET` | `/api/tax/rules` | List all configured tax rules |
| `GET` | `/api/tax/calculate` | Calculate tax for a given gross salary |

Swagger provides request/response examples for each endpoint.
