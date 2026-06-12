# SmartWarehouse API

An enterprise-grade, high-performance Warehouse Management System (WMS) backend built with **.NET 10**, adhering to the principles of **Clean Architecture** and **CQRS (Command Query Responsibility Segregation)**. Designed for scalability, security, and robust data integrity.

## 🚀 Key Features

- **CQRS Architecture**: Complete separation of read (Queries) and write (Commands) operations using the **MediatR** library.
- **Containerized Database**: Automated database provisioning with **PostgreSQL** running inside a **Docker** container.
- **Robust Security**: API protection via **JWT (JSON Web Token) Authentication** and Role-Based Authorization.
- **Automated Validation**: Requests are validated before reaching handlers using **FluentValidation** integrated into a custom **MediatR Pipeline Behavior**.
- **Enterprise Error Handling**: Centralized exception management via `IExceptionHandler` returning standardized **Problem Details (RFC 7807)** JSON objects.
- **Automated Testing**: Comprehensive unit testing suite using **xUnit** and EF Core's **InMemory Database provider** to ensure business logic regressions are prevented.

---

## 🛠️ Tech Stack & Tools

| Technology | Purpose |
| :--- | :--- |
| **.NET 10 Web API** | Core framework for cross-platform backend services |
| **PostgreSQL** | Production-ready relational database |
| **Entity Framework Core** | Modern Object-Relational Mapper (ORM) with Migrations |
| **Docker & Docker Compose** | Infrastructure containerization and orchestration |
| **MediatR** | In-process messaging for decoupled CQRS implementation |
| **FluentValidation** | Strongly-typed, expressive business rule validation |
| **JWT Bearer Auth** | Secure stateless session management |
| **xUnit & EF InMemory** | Unit testing framework and isolated data mocking |

---

## 📐 Architecture Overview

The system isolates dependencies by leveraging a structured directory approach within the API layer, moving towards a full Clean Architecture layout:

```text
SmartWarehouse/
├── SmartWarehouse.API/
│   ├── Application/
│   │   ├── Behaviors/          # MediatR Pipeline Behaviors (Validation)
│   │   └── Products/           # Domain-specific feature splitting
│   │       ├── Commands/       # State-changing operations (Create, Update, Delete)
│   │       └── Queries/        # Data-retrieval operations (GetAll, GetById)
│   ├── Controllers/            # Thin HTTP Endpoints passing payloads to MediatR
│   ├── Infrastructure/         # EF Core DbContext, Migrations, Global Error Handlers
│   └── Properties/
└── SmartWarehouse.UnitTests/   # Isolated xUnit Testing Project
```

---

## 🚦 Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Installation & Run

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/SmartWarehouse.git
   cd SmartWarehouse
   ```

2. **Spin up the database infrastructure via Docker**
   ```bash
   docker-compose up -d
   ```

3. **Apply Database Migrations & Run the Application**
   ```bash
   cd SmartWarehouse.API
   dotnet ef database update
   dotnet run
   ```
   The API will start listening, typically on `http://localhost:5000` or `https://localhost:5001`.

4. **Execute the Unit Tests**
   Navigate to the testing project folder and run:
   ```bash
   cd ../SmartWarehouse.UnitTests
   dotnet test
   ```

---

## 🔑 API Endpoints Reference

All endpoints under `/api/products` require a valid `Bearer <JWT_TOKEN>` header.

| Method | Endpoint | Description | Auth Required |
| :--- | :--- | :--- | :---: |
| `POST` | `/api/auth/login` | Authenticate user & receive JWT token | No |
| `GET` | `/api/products` | Retrieve all products mapped to DTOs | Yes |
| `POST` | `/api/products` | Create a new product asset | Yes |
| `PUT` | `/api/products/{id}` | Update an existing product by GUID | Yes |
| `DELETE` | `/api/products/{id}`| Remove a product entry from inventory | Yes |

### Example Payloads

#### Auth Request (`POST /api/auth/login`)
```json
{
  "username": "admin",
  "password": "admin123"
}
```

#### Create Product Request (`POST /api/products`)
```json
{
  "name": "Barcode Scanner HD-42",
  "sku": "SCAN-HD42-2026",
  "quantity": 45,
  "price": 299.99
}
```

#### Error Response Format (RFC 7807)
If validation fails, the API gracefully intercepts the workflow and returns:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation Failed",
  "status": 400,
  "detail": "One or more validation errors occurred.",
  "instance": "/api/products",
  "errors": {
    "Price": [
      "Product price must be greater than zero."
    ]
  }
}
```

---

## 📝 License
This project is licensed under the MIT License.