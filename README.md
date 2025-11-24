# .NET 9 Authentication Microservice

A modern, production-ready authentication microservice built with .NET 9, featuring Clean Architecture, Aspire orchestration, and event-driven communication using MassTransit.

## 🚀 Features

- **🏗️ Clean Architecture** - Separation of concerns with Domain, Application, Infrastructure layers
- **🔐 JWT Authentication** - Secure token-based authentication with ASP.NET Core Identity
- **🐰 Event-Driven Architecture** - MassTransit with RabbitMQ for reliable messaging
- **🌐 API Gateway** - YARP reverse proxy for centralized routing
- **📊 .NET Aspire Orchestration** - Container orchestration and service discovery
- **🗄️ Entity Framework Core** - Code-first database approach with SQL Server
- **📝 OpenAPI/Swagger** - Comprehensive API documentation
- **🔍 Observability** - Built-in logging, metrics, and distributed tracing

## 🏛️ Architecture Overview
```
┌─────────────────────────────────────────────────────────────────┐
│                        API Gateway (YARP)                       │
│                     Port: 5054 (Gateway)                        │
└─────────────────────┬───────────────────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────────────────┐
│                     Auth.Api                                    │
│                 Port: 7001 (HTTPS)                              │
│              • JWT Authentication                               │
│              • User Registration/Login                          │
│              • ASP.NET Core Identity                            │
└─────────────────────┬───────────────────────────────────────────┘
                      │
┌────▼────┐              ┌──────────────┐
│   SQL   │              │   RabbitMQ   │
│ Server  │              │   Message    │
│   DB    │              │    Queue     │
└─────────┘              └──────────────┘
```

### 📁 Project Structure
```
AuthMicroservice/
├── src/
│   ├── Auth.Domain/                    # Domain entities and interfaces
│   ├── Auth.Application/               # Use cases and application logic
│   ├── Auth.Infrastructure/            # External concerns (DB, MassTransit)
│   ├── Auth.Api/                       # API endpoints and controllers
│   ├── Auth.ApiGateway/                # API Gateway with YARP
│   └── Auth.Contracts/                 # Shared contracts and events
├── AppHost/                            # Aspire orchestration
└── ServiceDefaults/                    # Shared Aspire configurations
```

## 🛠️ Technology Stack

| Component | Technology | Purpose |
|-----------|------------|---------|
| **Runtime** | .NET 9 | Latest .NET platform |
| **Web Framework** | ASP.NET Core | REST API development |
| **Authentication** | ASP.NET Core Identity + JWT | User management and token auth |
| **Database** | SQL Server + Entity Framework Core | Data persistence |
| **Messaging** | MassTransit + RabbitMQ | Event-driven communication |
| **API Gateway** | YARP (Yet Another Reverse Proxy) | Request routing and load balancing |
| **Orchestration** | .NET Aspire | Container orchestration and service discovery |
| **Architecture** | Clean Architecture | Maintainable code structure |

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [JetBrains Rider](https://www.jetbrains.com/rider/) or Visual Studio 2022

### 🔧 Installation

1. **Clone the repository**
```bash
   git clone https://github.com/davideshett/Authy.git
```

2. **Restore dependencies**
```bash
  dotnet restore
```

3. **Run with Aspire**
```bash
  dotnet run --project AppHost
```
