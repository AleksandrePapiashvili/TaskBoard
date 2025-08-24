# TaskBoard (ASP.NET Core MVC)

**TaskBoard** is a simple task management web application built with **ASP.NET Core MVC**.  
It allows creating, editing, deleting, and managing tasks with statuses (*ToDo → Doing → Done*) and priorities (*Low / Medium / High*).  
The project demonstrates **Entity Framework Core integration with SQL Server**, **Bootstrap-based UI with dark/light theme toggle**, and **xUnit tests**.

---

## ✨ Features
- Full CRUD for tasks (Create / Read / Update / Delete)
- Status workflow: **ToDo → Doing → Done → Reopen**
- Sorting by **date** or **priority**
- Validations via **DataAnnotations**
- **Bootstrap 5.3** responsive UI
- Dark/Light theme toggle (saved in localStorage)
- Unit tests with **xUnit**

---

## 🧰 Tech Stack
- .NET 8  
- ASP.NET Core MVC (Razor Views)  
- Entity Framework Core (SQL Server LocalDB)  
- Bootstrap 5.3 (via CDN)  
- xUnit (unit tests)  

---

## 📦 Requirements
- .NET 8 SDK  
- SQL Server LocalDB (installed with Visual Studio)  
- Visual Studio 2022 / Rider / `dotnet` CLI  

---

## ⚙️ Database & Migrations
Create database with EF Core migrations:
```bash
dotnet ef database update
```
---

## ▶️ Run
Visual Studio

Open solution in Visual Studio

Run with F5 (Debug) or Ctrl+F5 (Without Debugging)

Open in browser:
https://localhost:<your_port>/Board
(example: https://localhost:7179/Board)

CLI
dotnet restore
dotnet ef database update
dotnet run


Then open: https://localhost:<your_port>/Board

## 🧪 Tests

Run tests with:

dotnet test


Tests include:

Default status is ToDo

Validation error when Title is empty

Allowed transition (ToDo → Doing)

Forbidden transition (ToDo → Done)

## 📂 Project Structure
- **Controllers/** — MVC controllers (BoardController handles CRUD + status changes)  
- **Models/** — domain models (`TaskItem`, `TaskStatus`, `TaskPriority`, `TaskWorkflow`)  
- **Data/** — EF Core DbContext (`AppDbContext`) and Migrations  
- **Views/** — Razor views for tasks (Index, Create, Edit, Details, Delete)  
- **Shared/** — shared layout (`_Layout.cshtml`, Bootstrap + theme toggle)   
- **Tests/** — xUnit tests (`TaskItemTests`, `ValidationHelper`)  
