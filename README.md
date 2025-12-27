# GHARpe Backend Solution

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?style=flat&logo=blazor)
![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?style=flat&logo=sqlite)
![License](https://img.shields.io/badge/License-MIT-blue.svg)

**GHARpe** is a robust backend solution and administrative portal designed for managing job listings, user authentication, and service categories. Built with the latest **.NET 9.0** framework, it features a high-performance RESTful API and a modern Blazor Server-based Admin Portal.

---

## 📋 Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Architecture & Technologies](#architecture--technologies)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Running the Application](#running-the-application)
- [Authentication & Roles](#authentication--roles)
- [API Documentation](#api-documentation)
- [Contributing](#contributing)

---

## 🔍 Overview

The GHARpe solution provides a scalable architecture for service-oriented applications. It handles the core business logic for job management, including creation, categorization, and scheduling, while providing a secure environment with role-based access control (RBAC).

The solution consists of two main applications:
1.  **GHARpe.Api**: A RESTful API that serves data to clients and handles business logic.
2.  **GHARpe.AdminPortal**: A web-based administrative interface for managing the system.

---

## ✨ Key Features

### 🔐 Authentication & Security
*   **JWT Authentication**: Secure, token-based authentication for API endpoints.
*   **Role-Based Access Control (RBAC)**: Distinct permissions for **Admin** and **User** roles.
*   **Secure Password Hashing**: Industry-standard encryption for user credentials.

### 💼 Job & Service Management
*   **Job Listings**: Create, read, update, and delete (CRUD) job entries.
*   **Category Management**: Organize jobs into specific categories (e.g., Plumbing, Electrical, HVAC).
*   **Scheduling**: Manage user schedules and job assignments.

### 🛠 Administrative Tools
*   **User Management**: View and manage system users.
*   **API Logging**: comprehensive logging system to track API usage and errors.
*   **Dashboard**: Visual overview of system status and key metrics.

### ⚡ Real-time Capabilities
*   **SignalR Integration**: Ready for real-time notifications and updates.

---

## 🏗 Architecture & Technologies

This project is built using a modern .NET stack:

*   **Framework**: [.NET 9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
*   **Backend API**: ASP.NET Core Web API
*   **Frontend Portal**: Blazor Server
*   **Database**: SQLite (via Entity Framework Core)
*   **ORM**: Entity Framework Core
*   **Documentation**: Swagger / OpenAPI
*   **Testing/Scraping**: Playwright

---

## 📂 Project Structure

The solution is organized into three primary projects:

```
GHARpe-Backend/
├── GHARpe.Api/              # The Backend REST API
│   ├── Controllers/         # API Endpoints (Auth, Jobs, Categories)
│   ├── Data/                # DB Context and Migrations
│   ├── Services/            # Business Logic Services
│   └── appsettings.json     # Configuration (JWT, Connection Strings)
│
├── GHARpe.AdminPortal/      # The Blazor Admin Interface
│   ├── Pages/               # UI Pages (Dashboard, Login, Settings)
│   ├── Services/            # Frontend Services & API Client
│   └── Shared/              # Layouts and Components
│
└── GHARpe.Shared/           # Shared Library
    ├── Models/              # Database Entities (User, Job, Category)
    └── DTOs/                # Data Transfer Objects
```

---

## 🚀 Getting Started

Follow these steps to get the project up and running on your local machine.

### Prerequisites

*   **[.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)** installed on your machine.
*   A code editor like **Visual Studio Code** or **Visual Studio 2022**.

### Installation

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/your-username/GHARpe-Backend.git
    cd GHARpe-Backend
    ```

2.  **Restore dependencies**:
    ```bash
    dotnet restore
    ```

### Running the Application

You need to run both the API and the Admin Portal. It is recommended to run them in separate terminal windows.

#### 1. Start the API
The API will initialize the SQLite database and seed default data automatically on the first run.

```bash
cd GHARpe.Api
dotnet run
```
*   **API URL**: `https://localhost:7093` (or `http://localhost:5283`)
*   **Swagger UI**: `https://localhost:7093/swagger`

#### 2. Start the Admin Portal

```bash
cd GHARpe.AdminPortal
dotnet run
```
*   **Portal URL**: `https://localhost:7118` (or `http://localhost:5081`)

---

## 🛡 Authentication & Roles

The system comes pre-seeded with default accounts for testing.

### Default Credentials

| Role | Email | Password | Access Level |
|------|-------|----------|--------------|
| **Admin** | `admin@gharpe.com` | `admin123` | Full System Access |
| **User** | `user@gharpe.com` | `password123` | Restricted Access |

> **⚠️ Important**: Please change these passwords immediately if deploying to a production environment.

### JWT Configuration
The JWT settings can be found in `GHARpe.Api/appsettings.json`. Ensure you update the `Jwt:Key` for production security.

---

## 📖 API Documentation

The API is fully documented using Swagger (OpenAPI). Once the API project is running, navigate to:

👉 **[https://localhost:7093/swagger](https://localhost:7093/swagger)**

Here you can explore all available endpoints, test requests, and view the required data models.

---

## 🤝 Contributing

Contributions are welcome! If you'd like to improve GHARpe, please follow these steps:

1.  Fork the repository.
2.  Create a new feature branch (`git checkout -b feature/AmazingFeature`).
3.  Commit your changes (`git commit -m 'Add some AmazingFeature'`).
4.  Push to the branch (`git push origin feature/AmazingFeature`).
5.  Open a Pull Request.

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
