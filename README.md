# 🏢 Corporate Event Management System (API)

A comprehensive backend API for managing corporate events, tasks, and team assignments. This project is built using **.NET 9 Web API** and **PostgreSQL**, following industry-standard design principles.

---

## 🚀 Key Features

* **N-Tier (Layered) Architecture:** Clean separation of concerns between API, Data Access, and Entities.
* **Relational Database Integrity:** Seamless data mapping utilizing foreign keys, strict check constraints, and cascading deletes (`ON DELETE CASCADE`).
* **Advanced Task Assignment Management:** A robust **Many-to-Many** relationship allowing multiple users to be assigned to a single task via a junction table (`task_assignments`).
* **Secure DTO (Data Transfer Object) Pattern:** Clean API responses that eliminate circular reference loops and keep sensitive or redundant fields hidden from the client.
* **PostgreSQL UTC Handling:** Configured to manage date-time differences gracefully.

---

## 🏗️ Architectural Layers

The solution is divided into three distinct projects to maintain a clean architecture:

1.  **`CorporateEventManagement.API`**
    * Handles incoming HTTP requests, route definitions, and request/response filtering.
    * Utilizes lightweight, performance-optimized **DTOs** to feed client requests.
2.  **`CorporateEventManagement.DataAccess`**
    * Manages database communication through Entity Framework Core (EF Core).
    * Contains the `AppDbContext` and explicit table/relationship definitions.
3.  **`CorporateEventManagement.Entities`**
    * Defines core database models (`User`, `Event`, `Task`, `Department`, `Role`).

---

## 📊 Database Schema & Relationships

The underlying database consists of highly relational PostgreSQL tables structured as follows:

* **Departments & Roles ➡️ Users (One-to-Many):** Users are tied dynamically to their corporate departments and functional roles.
* **Events ➡️ Tasks (One-to-Many):** Every corporate event (e.g., *Global Tech Summit*) can have multiple micro-tasks.
* **Users 👥 Tasks (Many-to-Many):** Managed smoothly via the `task_assignments` bridge table, enabling full collaboration on individual tasks.

---

## 🔌 API Endpoints Showcase

The API exposes a set of RESTful endpoints organized logically by resource:

### 📅 Event Operations (`api/event`)
* `GET /api/event` - Fetches all planned and active corporate events.
* `POST /api/event` - Registers a new event with financial budget tracking.

### 📋 Task & Assignment Operations (`api/task`)
* `GET /api/task` - Retrieves all tasks accompanied by their event names and currently assigned team members.
* `POST /api/task` - Creates a new task bound directly to a parent event.
* `GET /api/task/assign` - An overview of all task allocations across the entire team.
* `POST /api/task/assign` - Assigns a specific user to a task via request body payloads (`TaskId`, `UserId`).
* `DELETE /api/task/assign` - Seamlessly removes a user assignment from a task.

### 🏢 Department Operations (`api/department`)
* `GET /api/department` - Lists all corporate departments alongside their complete roster of active employees.

---

## 🛠️ Tech Stack & Prerequisites

* **Backend Framework:** .NET 9.0 (C#)
* **Database Engine:** PostgreSQL
* **ORM:** Entity Framework Core (EF Core)
* **API Testing Tool:** Postman

---

## ⚙️ How to Run the Project Locally

1. Clone or download the files into your local directory.
2. Configure your PostgreSQL connection string within the `appsettings.json` file inside the `.API` project.
3. Open your preferred terminal and navigate to the root directory.
4. Execute the following command to build and spin up the Web API server:
   ```bash
   dotnet run --project CorporateEventManagement.API"
