# Attendance Management System

ASP.NET Core MVC application with **Face Recognition** and **QR Scanner** (placeholders), attendance tracking, leave management, overtime calculation, and automated salary/payroll with PDF reports.

## Tech Stack

- **Frontend:** ASP.NET Core MVC (Razor)
- **Backend:** C# / .NET 8
- **Database:** SQLite (default; can switch to SQL Server via connection string)
- **Auth:** ASP.NET Core Identity with role-based UI (Admin / Employee)
- **Reports:** QuestPDF for monthly attendance and salary PDFs

## Quick Start

1. **Run the application**
   ```bash
   dotnet run
   ```
2. Open **http://localhost:5265** (or the URL shown in the console).

3. **Login (seed accounts)**

   | Role    | Email                 | Password    |
   |---------|------------------------|-------------|
   | Admin   | admin@attendance.com   | Admin@123   |
   | Employee| john@attendance.com    | Employee@1  |
   | Employee| jane@attendance.com    | Employee@1  |

4. **First run:** The app applies migrations and seeds the database (admin + 2 employees, salary structures, sample attendance).

## Features (by role)

### Admin

- **Dashboard** – Total employees, today’s check-ins, pending leave count.
- **Employees** – Add, edit, deactivate employees (creates login account + employee profile).
- **Salary Structure** – Set monthly salary, working days per month, hourly rate (for overtime) per employee.
- **All Attendance** – View attendance by date for all employees.
- **Leave Requests** – Approve or reject leave with optional remarks.
- **Payroll** – Generate/update payroll for a month; view salary slips (present/absent, leave deduction, overtime, final salary).
- **Reports** – Download **Monthly Attendance PDF** and **Monthly Salary PDF** for a chosen year/month.

### Employee

- **Dashboard** – Quick status and links.
- **Mark Attendance** – Check-in / Check-out (manual; QR/Face placeholders noted in UI).
- **My Attendance** – View own attendance history.
- **My Leaves** – Apply for leave (Casual, Sick, Earned); view status.
- **My Salary Slips** – View generated slips.

## Salary Formula (as per requirements)

- **Salary per day** = Monthly salary ÷ Working days per month  
- **Leave deduction** = Absent days × Salary per day  
- **Overtime payment** = Overtime hours × Hourly rate  
- **Final salary** = Basic salary − Leave deduction + Overtime payment  

Standard working hours per day = 8 (used for overtime calculation).

## Database

- **Default:** SQLite, file `app.db` in the project root.
- **SQL Server:** Set connection string in `appsettings.json` and use `UseSqlServer` in `Program.cs` instead of `UseSqlite`.

## Face Recognition & QR Scanner

- **Current:** Manual check-in/check-out; UI notes that QR and Face options can be added.
- **QR:** Each employee has a unique `QrCode` (GUID); you can add a page to display QR and a scanner (e.g. camera + JS library) to mark attendance.
- **Face:** Placeholder for camera capture and recognition (e.g. OpenCV or cloud API); same flow can record attendance with method "Face".

## Project layout

- `Controllers/` – Home, Employees, SalaryStructure, Attendance, Leave, Payroll, Reports  
- `Models/` – ApplicationUser, Employee, SalaryStructure, Attendance, LeaveRequest, SalarySlip, SystemSettings  
- `Services/` – CurrentUser, Attendance, SalaryCalculation, ReportPdf  
- `Data/` – ApplicationDbContext, DbSeeder, Migrations  
- `Views/` – Role-based layout with sidebar; dashboard and CRUD views  

## Step-by-step plan

See **PROJECT_PLAN.md** for the full requirement breakdown and implementation steps.
