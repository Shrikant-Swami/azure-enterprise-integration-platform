# Azure Enterprise Integration Platform

Enterprise-grade Event-Driven Integration Platform built using Azure Services, .NET, PostgreSQL,Auth2.0, Azure Service Bus, and Azure Functions.

## 🚀 Overview

This project demonstrates an end-to-end event-driven architecture using Microsoft Azure integration services and .NET.

 
---

## 🏗️ Architecture(Project Structure)

```text
Customer API
      │
      ▼
Database(PostgreSQL)
      │
      ▼
Azure (Function,Service Bus)
      │
      ▼
  Notification
      │
      ▼
 Containerization
      │
      ▼
 Cloud Deployment
      │
      ▼
  Security
      │
      ▼
   DevOps
```
Solution structure showing Customer API, Notification API and Azure Function.

![Project Structure](docs/screenshots/project-structure.png)

---

## 🛠️ Technology Stack

### Backend

- .NET 10
- ASP.NET Core Web API
- Azure Functions
- Entity Framework Core
- Azure DevOps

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

## Customer Records

Customer records persisted in PostgreSQL.

![Customer Records](docs/screenshots/customer-records.png)

---

## Notification Records

Notification records created from Azure Function event processing.

![Notification Records](docs/screenshots/notification-records.png)

---
## Docker Images Created

Successfully created Customer API and Notification API Docker images.
![Docker created](docs/screenshots/docker-images-created.png)

## Docker Build Success

Successfully built Customer API and Notification API Docker images.
![Docker Build](docs/screenshots/docker-compose-build-success.png)

## Docker Compose Execution

Successfully running Customer API and Notification API Docker images.
![Docker running](docs/screenshots/docker-compose-running.png)

## Running Containers

Successfully running Customer API and Notification API Docker containers.
![Docker containers running](docs/screenshots/docker-containers-running.png)

---

## Azure Container Registry Push

Azure ACR tagging Customer API and Notification API.
![Azure ACR tagging](docs/screenshots/docker-image-tagging.png)

## ACR Repository View

Azure ACR tagging acr-push.
![Azure ACR tagging](docs/screenshots/acr-push-success.png)

## ACR Image Versioning
Azure ACR repositories after acr-push.
![Azure ACR repo](docs/screenshots/acr-repositories.png)
![Azure ACR repo](docs/screenshots/acr-repositories1.png)

---

## 🛠️ Azure Container Apps Deployment

## Customer API Container App

Azure container-app customer-api
![Azure container-app](docs/screenshots/customer-api-container-app-created.png)

Azure   customer-api cloud
![Azure container-app](docs/screenshots/customer-api-cloud-swagger.png)

## Notification API Container App

Azure  notification-api-cloud
![Azure container-app](docs/screenshots/notification-api-cloud-swagger.png)
Azure container-app customer-api | notification-api
![Azure container-app](docs/screenshots/notification-api-container-app-created.png)

---

## API Management Instance
Azure APIM
![Azure APIM](docs/screenshots/apim-created.png)

## Customer API Imported Into APIM
Azure APIM
![Azure APIM](docs/screenshots/apim-customer-api-import.png)
![Azure APIM](docs/screenshots/acr-image-versioning.png) 
![Azure APIM](docs/screenshots/container-app-health-success.png) 

## API Gateway Routing Success
Azure APIM
![Azure APIM](docs/screenshots/apim-gateway-routing-success.png) 

---

## App Registration
![Azure Entra App Registration](docs/screenshots/entra-app-registration-created.png) 
 
## API Scope Configuration
![Azure Entra entra-api-scope-created](docs/screenshots/entra-api-scope-created.png) 

## OAuth 2.0 Token Generation
![Azure Entra entra-api-token](docs/screenshots/token.png) 
## JWT Token Validation
![Azure Entra entra-api-valdation](docs/screenshots/tokenvalidated.png)

## Protected Azure Endpoint Access
![Azure Entra entra-oauth2 authentication](docs/screenshots/jwt-auth-azure-success.png) 

---

## Azure DevOps CI/CD
### Continuous Integration Pipeline
Implemented Azure DevOps YAML-based CI pipeline.
Features:
- Source Control Integration (GitHub)
- Automated Build Validation
- Automated Testing
- Build Artifact Publication
- Continuous Integration

### Pipeline Execution
![Azure devops build success](docs/screenshots/azure-devops-build-success.png) 
### Pipeline Job Details
![Azure DevOps YAML Pipeline ](docs/screenshots/azure-devops-pipeline-review.png) 
![Azure Pipeline job details](docs/screenshots/azure-devops-job-details.png) 

## 📂 Solution Structure

```text
CustomerPortal
│
├── Customer.Api
│   ├── Controllers
│   ├── Services
│   ├── Repositories
│   ├── DTOs
│   ├── Entities
│   ├── Middleware
│   └── Data
│
├── Notification.Api
│   ├── Controllers
│   ├── Services
│   ├── Repositories
│   └── Data
│
├── CustomerProcessor.Function
│   ├── Functions
│   └── Models
│
├── docs
│   └── screenshots
│
└── azure-pipelines.yml
```

---

## 🏗️ Enterprise Cloud Architecture

```text
Client
   │
   ▼
Microsoft Entra ID
   │
   ▼
Azure API Management
   │
   ▼
Azure Container Apps
   │
   ├── Customer API
   │
   └── Notification API
           │
           ▼
Azure Service Bus
           │
           ▼
Azure Function
           │
           ▼
PostgreSQL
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

## ✅ Cloud Platform Capabilities

### Application Development

- ASP.NET Core Web API
- Entity Framework Core
- Repository Pattern
- Service Layer Architecture
- Dependency Injection
- Global Exception Handling
- Health Checks
- Serilog Logging

### Azure Integration Services

- Azure Service Bus
- Azure Functions
- Event-Driven Architecture
- Asynchronous Messaging
- Microservice Communication

### Cloud-Native Deployment

- Docker
- Docker Compose
- Azure Container Registry (ACR)
- Azure Container Apps

### Security

- Microsoft Entra ID
- OAuth 2.0 Client Credentials Flow
- JWT Authentication
- Protected API Endpoints

### API Governance

- Azure API Management (APIM)
- Subscription Keys
- Gateway Routing
- Secure API Exposure

### DevOps

- Azure DevOps
- YAML CI Pipeline
- Automated Build Validation
- Automated Testing
- GitHub Integration

---

## 🚀 Potential Future Enhancements

- Azure Database for PostgreSQL Flexible Server
- Application Insights Monitoring
- Managed Identity Integration
- Infrastructure as Code (Bicep/Terraform)
- Automated Container App Deployments
- Distributed Tracing & Observability

---

## 📚 Learning Outcomes

This project demonstrates hands-on experience with:

- Azure Integration Services
- Event-Driven Architecture
- Cloud-Native Development
- Secure API Development
- OAuth 2.0 & JWT Authentication
- Azure API Management
- Azure Containerization Strategy
- CI/CD Fundamentals
- Azure DevOps Pipelines
- Enterprise Application Design

---

## 👨‍💻 Author

**Shrikant Swami**

Azure | .NET | Cloud Integration | API Management | DevOps | Event-Driven Architecture