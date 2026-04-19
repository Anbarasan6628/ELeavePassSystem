# 🎓 E-Leave Gate Pass System — Telangana University

A digital gate pass management system for college students built with **Angular** (frontend) and **.NET 8 Clean Architecture** (backend), using **SQLite** as the database.

---

## 📋 Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Manual Setup](#manual-setup)
- [Default Login Credentials](#default-login-credentials)
- [Project Structure](#project-structure)
- [API Endpoints](#api-endpoints)

---

## ✨ Features

| Role | Capabilities |
|------|-------------|
| **Student** | Apply for gate pass, view status, check attendance |
| **Faculty** | Approve/reject gate pass requests, view assigned students |
| **HOD** | Final approval, department-level dashboard |
| **Admin** | Manage users, departments, full system access |

---

## 🛠 Tech Stack

**Backend**
- .NET 8 Web API
- Clean Architecture (Domain / Application / Infrastructure / API)
- Entity Framework Core 8 + SQLite
- JWT Authentication
- BCrypt Password Hashing

**Frontend**
- Angular 17+ (Standalone Components)
- Angular Material UI
- SCSS
- RxJS

---

## ✅ Prerequisites

Make sure these are installed before running `setup.bat`:

| Tool | Version | Download |
|------|---------|----------|
| .NET SDK | 8.0+ | https://dotnet.microsoft.com/download |
| Node.js | 18+ | https://nodejs.org |
| Angular CLI | 17+ | `npm install -g @angular/cli` |
| Git | Any | https://git-scm.com |

---

## ⚡ Quick Start

```bash
# Clone the repository
git clone <YOUR_REPO_URL>
cd ELeavePass

# First time setup (installs dependencies + runs migrations)
setup.bat

# Start both backend and frontend
start.bat
```

Then open your browser at: **http://localhost:4200**

---

## 🔧 Manual Setup

### Backend

```bash
cd ELeavePass.API
dotnet restore
dotnet ef database update --project ../ELeavePass.Infrastructure --startup-project .
dotnet run
```

API runs at: `https://localhost:7000` / `http://localhost:5000`

### Frontend

```bash
cd eleavepass-ui
npm install
ng serve
```

UI runs at: `http://localhost:4200`

---

## 🔑 Default Login Credentials

> **Password for all accounts:** `Admin@123`

| Role | Email | Name |
|------|-------|------|
| Admin | admin@telangana.edu | Super Admin |
| HOD | hod@telangana.edu | Dr. R. Prasad |
| Faculty | faculty@telangana.edu | Mrs. K. Shirisha |
| Student 1 | student1@telangana.edu | Bachhu Yogishwar |
| Student 2 | student2@telangana.edu | Boge Shiva Teja |
| Student 3 | student3@telangana.edu | Avula Adharsh |

---

## 📁 Project Structure

```
ELeavePass/
├── ELeavePass.Domain/          # Entities, Enums, Interfaces
├── ELeavePass.Application/     # Use Cases, DTOs, Services
├── ELeavePass.Infrastructure/  # EF Core, Migrations, Repositories
├── ELeavePass.API/             # Controllers, Middleware, Program.cs
├── eleavepass-ui/              # Angular Frontend
├── setup.bat                   # One-time setup script
├── start.bat                   # Start both servers
└── README.md
```

---

## 🌐 API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login and get JWT token |

### Gate Pass
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/gatepass` | Get all gate passes |
| POST | `/api/gatepass` | Create new request |
| PUT | `/api/gatepass/{id}/faculty-action` | Faculty approve/reject |
| PUT | `/api/gatepass/{id}/hod-action` | HOD approve/reject |

### Students
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/students` | Get all students |
| GET | `/api/students/{id}/attendance` | Get student attendance |

---

## 📝 Notes

- The database file (`eleavepass.db`) is auto-created on first run via EF migrations.
- JWT token expires in 8 hours by default.
- Do **not** commit the `.db` file to production repos (already in `.gitignore`).

---

## 👨‍💻 Developed By

Built as a college project for **Telangana University** Department of Computer Science.
