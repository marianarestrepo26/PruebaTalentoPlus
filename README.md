#  TalentoPlus — Employee Management System

## Project Overview

TalentoPlus is an employee management system built as a **single ASP.NET Core Monolith**, integrating the Web Admin (Razor Pages), REST API, and Infrastructure within one application project. The solution prioritizes Clean Architecture principles for clear logical separation.

*   **Database:** PostgreSQL (Dockerized, Schema-First/EnsureCreated).
*   **Security:** ASP.NET Core Identity (Web) and JWT (API).
*   **Target Framework:** .NET 9.0 (Set to net8.0 in Docker for stability).

## 🛠 Technologies Used (Monolithic Architecture)

| Technology | Role |
| :--- | :--- |
| **ASP.NET Core (Monolith)** | Web Interface (Razor Pages) & REST API. |
| **PostgreSQL** | Database persistence. |
| **Clean Architecture** | Logical separation (Domain, Application, Infrastructure). |
| **Entity Framework Core** | ORM (Data Access). |
| **Identity + JWT** | Authentication & Authorization. |
| **Docker / Docker Compose** | Containerization of App + DB. |
| **QuestPDF** | Dynamic PDF Generation (CV/Hoja de Vida). |
| **EPPlus** | Excel Import/Export. |
| **Gemini AI (or similar)** | Natural Language Querying in Dashboard. |

## 🐳 Deployment with Docker

**Critical Pre-requisites:**
1.  Docker and Docker Compose must be installed.
2.  The `.env` file must be present in the same directory as `docker-compose.yml`.

**Deployment Steps:**

1.  Navigate to the project root directory (where `docker-compose.yml` resides).
2.  Execute the build and run command:

    ```bash
    sudo docker compose up --build
    ```

## 🌐 Service Access Points

| Service | URL |
| :--- | :--- |
| **Web Admin Login** | `http://localhost:8080/Login` (Check your console for the actual port) |
| **REST API Swagger** | `http://localhost:8080/swagger` |
| **PostgreSQL DB** | Host: `localhost` (Port: `5432` or the one you configured, e.g., `5433`). |

## 🔑 Access Credentials

| Module | Role | Username (From .env) | Password (From .env) |
| :--- | :--- | :--- | :--- |
| **Web & API Login** | Administrator | `adminrrhh@talentoplus.com` | `Admin123*` |

*Note: The Admin user and required roles are automatically seeded (`EnsureCreatedAsync`) upon first application startup.*

## 🔧 Environment Variables (.env)

| Variable | Usage |
| :--- | :--- |
| `DB_USER`, `DB_PASSWORD` | PostgreSQL credentials. |
| `ConnectionStrings__DefaultConnection` | The full connection string for the App container. |
| `JWT_KEY` | Secret key for generating and validating JWTs. |
| `SMTP_USER`, `SMTP_PASSWORD` | Credentials for mandatory REAL email sending (e.g., Gmail App Password). |
| `GEMINI_API_KEY` | Key for the AI service integration. |

## 📄 Final Deliverables

The solution fulfills all project requirements, including:
*   Full CRUD for Employees (Web App).
*   Excel Import, PDF Generation, and AI Dashboard section.
*   Public and Protected JWT API endpoints.
*   **Full Dockerization** of App and DB.

**Link to Repository:**
🔗 https://github.com/marianarestrepo26/PruebaTalentoPlus.git