# Attendance Management System – Step-by-Step Implementation Plan

## Project Overview
**Purpose:** ASP.NET-based Attendance Management System with Face Recognition and QR Scanner for employee authentication, plus automated salary calculation from attendance, leaves, and overtime.

**Tech Stack:** ASP.NET Core MVC, C#, SQL Server, Entity Framework Core, Face Recognition (OpenCV/API), QR Scanner (Camera API), RDLC/PDF for reports.

---

## Requirements Breakdown (No Missing Items)

### Module 1 – Admin Module
| # | Requirement | Acceptance |
|---|-------------|------------|
| 1.1 | Manage employees (CRUD) | Add, Edit, Delete, List employees |
| 1.2 | View reports | Monthly attendance, salary, leave reports |
| 1.3 | Manage salary structure | Set basic salary, working days, hourly rate per employee/role |

### Module 2 – Employee Module
| # | Requirement | Acceptance |
|---|-------------|------------|
| 2.1 | Mark attendance via Face Recognition | Employee can check-in/out using face |
| 2.2 | Mark attendance via QR Code | Employee can check-in/out using assigned QR |

### Module 3 – Face Recognition Authentication
| # | Requirement | Acceptance |
|---|-------------|------------|
| 3.1 | Secure login using camera | Capture face, match with stored data, grant access |

### Module 4 – QR Code Scanner
| # | Requirement | Acceptance |
|---|-------------|------------|
| 4.1 | Unique QR per employee | Generate and display QR for each employee |
| 4.2 | Scan to mark attendance | Scan QR to record check-in/check-out |

### Module 5 – Attendance Tracking
| # | Requirement | Acceptance |
|---|-------------|------------|
| 5.1 | Daily check-in time | Store date, time, method (Face/QR) |
| 5.2 | Daily check-out time | Store date, time |
| 5.3 | View history | Employee and admin can view attendance history |

### Module 6 – Leave Management
| # | Requirement | Acceptance |
|---|-------------|------------|
| 6.1 | Apply leave | Employee submits leave request (date range, type, reason) |
| 6.2 | Approve leave | Admin approves/rejects |
| 6.3 | Leave balance / types | Sick, Casual, etc.; deduct from salary when absent |

### Module 7 – Overtime Calculation
| # | Requirement | Acceptance |
|---|-------------|------------|
| 7.1 | Calculate extra hours | Hours beyond standard working hours per day |
| 7.2 | Overtime payment | Overtime Hours × Hourly Rate |

### Module 8 – Salary Calculation
| # | Requirement | Acceptance |
|---|-------------|------------|
| 8.1 | Basic salary | Based on monthly working days |
| 8.2 | Per day salary | Monthly Salary ÷ Total Working Days |
| 8.3 | Leave deduction | Absent Days × Per Day Salary |
| 8.4 | Overtime payment | Overtime Hours × Hourly Rate |
| 8.5 | Final salary | Basic Salary − Leave Deduction + Overtime Payment |

### Module 9 – Report Generation
| # | Requirement | Acceptance |
|---|-------------|------------|
| 9.1 | Monthly attendance report | PDF export |
| 9.2 | Monthly salary report | PDF export |

---

## Salary Formula (Exact)

```
Salary Per Day     = Monthly Salary / Total Working Days (e.g. 22)
Leave Deduction    = Absent Days × Salary Per Day
Overtime Payment   = Overtime Hours × Hourly Rate
Final Salary       = Basic Salary − Leave Deduction + Overtime Payment
```

---

## Implementation Steps (Small, Testable Units)

### Phase 1 – Foundation (Step 1–4)
| Step | Task | Test |
|------|------|------|
| 1 | Create ASP.NET Core MVC project, SQL Server connection, EF Core | Run app, DB created |
| 2 | Create entities: User, Employee, Role, SalaryStructure, Attendance, Leave, Overtime, SalarySlip | Migrations apply |
| 3 | Seed: Admin user, sample employees, salary structure, working days config | Verify in DB |
| 4 | Login/Logout (username + password), role-based redirect (Admin vs Employee) | Login as Admin & Employee |

### Phase 2 – Admin & Employee Base (Step 5–7)
| Step | Task | Test |
|------|------|------|
| 5 | Admin: Employee CRUD (list, add, edit, delete) with clean UI | CRUD in browser |
| 6 | Admin: Salary structure management (per employee: basic salary, working days, hourly rate) | Save and display |
| 7 | Employee profile page (view own info, QR placeholder, face placeholder) | View as employee |

### Phase 3 – Attendance (Step 8–10)
| Step | Task | Test |
|------|------|------|
| 8 | Check-in / Check-out (manual button first for testing; store date, time, employee) | Mark attendance, see in list |
| 9 | QR code: Generate unique QR per employee; “Scan QR” page (camera/upload sim or manual employee select for testing) | Scan/select marks attendance |
| 10 | Face recognition: Placeholder page (camera capture + “Recognize” that maps to employee for testing) | Face flow marks attendance |

### Phase 4 – Leave & Overtime (Step 11–12)
| Step | Task | Test |
|------|------|------|
| 11 | Leave: Apply (employee), Approve/Reject (admin), list leaves; types: Sick, Casual | Apply and approve in UI |
| 12 | Overtime: Compute from attendance (hours beyond 8/day or configurable); display in admin/employee | Overtime shown correctly |

### Phase 5 – Salary & Reports (Step 13–15)
| Step | Task | Test |
|------|------|------|
| 13 | Salary calculation service: Per day, leave deduction, overtime, final salary (formula above) | Unit test + one employee run |
| 14 | Payroll run (monthly): Generate salary slips for all employees; store in DB | View salary slip in UI |
| 15 | Reports: Monthly attendance PDF, Monthly salary PDF (use library e.g. QuestPDF or similar) | Download PDFs in browser |

### Phase 6 – UI/UX & Polish (Step 16–17)
| Step | Task | Test |
|------|------|------|
| 16 | Consistent layout: sidebar/menu, responsive, clear labels, success/error messages | Click through all roles |
| 17 | Validation, error handling, and one final end-to-end test (login → attendance → leave → payroll → report) | Full flow in browser |

---

## Deliverables Checklist
- [ ] Database with all tables and seed data (admin + sample employees + salary structure)
- [ ] Admin: Employees, Salary structure, Reports, Leave approval
- [ ] Employee: Mark attendance (manual + QR + Face placeholder), Apply leave, View attendance/salary
- [ ] Salary calculation exactly as per formula
- [ ] PDF reports: Monthly attendance, Monthly salary
- [ ] User-friendly, effective UI; OOP and clean code; each step tested in browser

---

*Next: Start with Step 1 – Create project and database.*
