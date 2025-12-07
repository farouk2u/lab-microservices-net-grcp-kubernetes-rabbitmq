# Microservices with .NET, gRPC, Kubernetes & RabbitMQ LAB

A comprehensive microservices architecture demonstration showcasing modern distributed systems patterns using .NET 9, gRPC, Kubernetes, and RabbitMQ.

## Architecture Overview

This project implements a microservices architecture with two main services:

- **PlatformService**: Manages platform information and publishes events
- **CommandService**: Manages commands associated with platforms and consumes events

### Communication Patterns

1. **Synchronous Communication**: gRPC for inter-service communication
2. **Asynchronous Communication**: RabbitMQ message bus for event-driven architecture
3. **API Gateway**: Nginx Ingress for routing external requests

## Technologies & Skills Demonstrated

### Core Technologies
- **.NET 9** - Latest ASP.NET Core framework
- **C#** - Modern language features
- **Entity Framework Core** - ORM with InMemory and SQL Server providers
- **AutoMapper** - Object-to-object mapping

### Microservices Patterns
- **gRPC** - High-performance RPC framework for synchronous communication
- **RabbitMQ** - Message broker for asynchronous event-driven architecture
- **Pub/Sub Pattern** - Event publishing and subscription
- **API Gateway Pattern** - Centralized entry point via Nginx Ingress

### Container Orchestration
- **Docker** - Containerization with multi-stage builds
- **Kubernetes** - Container orchestration
- **Persistent Volumes** - Stateful data management for SQL Server
- **LoadBalancer & ClusterIP Services** - Service exposure strategies

### Database
- **SQL Server** - Production database with migrations
- **In-Memory Database** - Development/testing

## 📁 Project Structure

```
Microservices-dotnet/
├── PlatformService/          # Platform management service
│   ├── Controllers/          # API endpoints
│   ├── Models/              # Domain models
│   ├── Data/                # Repository pattern & EF Core DbContext
│   ├── Dtos/                # Data transfer objects
│   ├── Profiles/            # AutoMapper profiles
│   ├── AsyncDataServices/   # RabbitMQ publisher
│   ├── SyncDataServices/    # gRPC server & HTTP clients
│   ├── Protos/              # gRPC protocol definitions
│   ├── Migrations/          # EF Core migrations
│   └── Dockerfile           # Multi-stage Docker build
│
├── CommandService/           # Command management service
│   ├── Controllers/         # API endpoints
│   ├── Models/              # Domain models
│   ├── Data/                # Repository pattern & EF Core DbContext
│   ├── Dtos/                # Data transfer objects
│   ├── Profiles/            # AutoMapper profiles
│   ├── AsyncDataServices/   # RabbitMQ subscriber (background service)
│   ├── SyncDataServices/    # gRPC client
│   ├── EventProcessing/     # Event handlers & processing logic
│   ├── Protos/              # gRPC protocol definitions
│   └── Dockerfile           # Multi-stage Docker build
│
└── K8S/                      # Kubernetes manifests
    ├── platforms-depl.yaml  # Platform service deployment & services
    ├── commands-depl.yaml   # Command service deployment & services
    ├── rabbitmq-dep.yaml    # RabbitMQ deployment
    ├── mssql-plat-depl.yaml # SQL Server deployment with PVC
    ├── ingress-srv.yaml     # Ingress controller configuration
    └── local-pvc.yaml       # Persistent volume claim
```

## 🔧 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Kubernetes](https://kubernetes.io/) (enabled in Docker Desktop)
- [kubectl](https://kubernetes.io/docs/tasks/tools/)
