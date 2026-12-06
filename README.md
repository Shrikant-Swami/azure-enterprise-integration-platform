# Azure Enterprise Integration Platform

Enterprise-grade Event-Driven Integration Platform built using Azure Services, .NET, PostgreSQL, Azure Service Bus, and Azure Functions.

## 🚀 Overview

This project demonstrates an end-to-end event-driven architecture using Microsoft Azure integration services and .NET.

### Workflow

1. Customer data is stored in PostgreSQL.
2. A CustomerCreated event is published to Azure Service Bus.
3. Azure Function consumes the event.
4. Azure Function invokes Notification API.
5. Notification API stores notification details in PostgreSQL.

---

## 🏗️ Architecture

```text
Customer API
      │
      ▼
PostgreSQL (Customers)
      │
      ▼
Azure Service Bus
      │
      ▼
Azure Function
      │
      ▼
Notification API
      │
      ▼
PostgreSQL (Notifications)
```

---

## 🛠️ Technology Stack

### Backend

- .NET 10
- ASP.NET Core Web API
- Azure Functions
- Entity Framework Core

### Database

- PostgreSQL

### Azure Services

- Azure Service Bus
- Azure Functions

### Design Patterns

- Repository Pattern
- Service Layer Pattern
- Dependency Injection

### Monitoring & Logging

- Serilog
- Health Checks

### Documentation

- Swagger / OpenAPI

---

## ✅ Features Implemented

### Customer API

- Create Customer
- Get Customer By Id
- Get All Customers
- PostgreSQL Integration
- Service Bus Event Publishing

### Notification API

- Create Notification
- Get Notification By Id
- Get All Notifications
- PostgreSQL Integration

### Azure Function

- Service Bus Trigger
- Event Processing
- HTTP Integration with Notification API

### Cross-Cutting Concerns

- Global Exception Handling
- Structured Logging
- Health Checks
- Validation
- Dependency Injection

---

# 📸 Application Screenshots

## Customer API Response

Successful customer creation through Customer API.

![Customer API Response](docs/screenshots/customer-api-response.png)

---

## Customer Creation Success

Customer successfully persisted into PostgreSQL.

![Customer Creation Success](docs/screenshots/customer-creation-success.png)

---

## Azure Function Processing

Azure Function consuming CustomerCreated event from Azure Service Bus.

![Azure Function Processing](docs/screenshots/azure-function-processing.png)

---

## Function Event Processing

Function successfully calling Notification API.

![Function Event Processing](docs/screenshots/function-event-processing.png)

---

## Notification API Swagger

Notification microservice API documentation.

![Notification API Swagger](docs/screenshots/notification-api-swagger.png)

---

## Notification API Testing

Testing Notification API endpoints.

![Notification API Testing](docs/screenshots/notification-api-testing.png)

---

## Project Structure

Solution structure showing Customer API, Notification API and Azure Function.

![Project Structure](docs/screenshots/project-structure.png)

---

## Customer Records

Customer records persisted in PostgreSQL.

![Customer Records](docs/screenshots/customer-records.png)

---

## Notification Records

Notification records created from Azure Function event processing.

![Notification Records](docs/screenshots/notification-records.png)


## Docker Compose Build

Successfully built Customer API and Notification API Docker images.
![Docker Build](docs/screenshots/docker-compose-build-success.png)


## Docker Compose created

Successfully created Customer API and Notification API Docker images.
![Docker created](docs/screenshots/docker-images-created.png)

## Docker Compose running

Successfully running Customer API and Notification API Docker images.
![Docker running](docs/screenshots/docker-compose-running.png)

## Docker containers running

Successfully running Customer API and Notification API Docker containers.
![Docker containers running](docs/screenshots/docker-containers-running.png)

## Azure ACR tagging

Azure ACR tagging Customer API and Notification API.
![Azure ACR tagging](docs/screenshots/docker-image-tagging.png)

## acr-push-success

Azure ACR tagging acr-push.
![Azure ACR tagging](docs/screenshots/acr-push-success.png)

## acr-api-repositories 1

Azure ACR repositories after acr-push.
![Azure ACR repo](docs/screenshots/acr-repositories.png)

## acr-api-repositories 2

Azure ACR repositories after acr-push.
![Azure ACR repo](docs/screenshots/acr-repositories1.png)



## 🛠️ Azure Container Apps Deployment

## acr-container-app

Azure container-app customer-api
![Azure container-app](docs/screenshots/customer-api-container-app-created.png)


## acr-container-app

Azure container-app customer-api | notification-api
![Azure container-app](docs/screenshots/notification-api-container-app-created.png)

## Azure customer-api-cloud-swagger

Azure   customer-api cloud
![Azure container-app](docs/screenshots/customer-api-cloud-swagger.png)

## Azure notification-api-cloud-swagger

Azure  notification-api-cloud
![Azure container-app](docs/screenshots/notification-api-cloud-swagger.png)


## Azure APIM created
Azure APIM
![Azure APIM](docs/screenshots/apim-created.png)


## Azure APIM apim-customer-api-import
Azure APIM
![Azure APIM](docs/screenshots/apim-customer-api-import.png)


## Azure APIM acr-image-versioning V2
Azure APIM
![Azure APIM](docs/screenshots/acr-image-versioning.png) 
![Azure APIM](docs/screenshots/container-app-health-success.png) 

apim-gateway-routing-success.png

## Azure APIM apim-gateway-routing-success  V2
Azure APIM
![Azure APIM](docs/screenshots/apim-gateway-routing-success.png) 

## Microsoft Entra ID Authentication-App Registration
![Azure Entra App Registration](docs/screenshots/entra-app-registration-created.png) 

 
## Microsoft Entra ID Authentication-scope
![Azure Entra entra-api-scope-created](docs/screenshots/entra-api-scope-created.png) 

## Microsoft Entra ID Authentication api token validation
![Azure Entra entra-api-token](docs/screenshots/token.png) 
![Azure Entra entra-api-valdation](docs/screenshots/tokenvalidated.png)


## Microsoft Entra ID oauth2 authentication and secured azure container app endpoints
![Azure Entra entra-oauth2 authentication](docs/screenshots/jwt-auth-azure-success.png) 

---

## 📂 Solution Structure

```text
CustomerPortal
│
├── Customer.Api
├── Notification.Api
├── CustomerProcessor.Function
│
└── docs
    └── screenshots
```

---

## 🔄 End-to-End Workflow

```text
Customer Created
        │
        ▼
Customer API
        │
        ▼
PostgreSQL
        │
        ▼
Azure Service Bus
        │
        ▼
Azure Function
        │
        ▼
Notification API
        │
        ▼
Notifications Table
```

---

## 📈 Future Enhancements

- Docker
- Docker Compose
- Azure Container Registry (ACR)
- Azure Container Apps
- Azure API Management (APIM)
- Microsoft Entra ID Authentication
- OAuth 2.0 Authorization
- Azure DevOps CI/CD Pipeline
- Application Insights Monitoring
- Managed Identity Integration

---

## 📚 Learning Outcomes

This project demonstrates practical experience with:

- Azure Integration Services
- Event-Driven Architecture
- Asynchronous Messaging
- Microservice Communication
- Azure Functions
- Azure Service Bus
- PostgreSQL Integration
- Repository Pattern
- Service Layer Architecture
- Azure Development Practices

---

## 👨‍💻 Author

**Shrikant Swami**

Azure | .NET | Cloud Integration | Event-Driven Architecture