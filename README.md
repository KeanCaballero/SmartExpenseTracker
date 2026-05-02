# 💰 SmartExpense Tracker
**Role-Based Budget Management System | C# WinForms + MySQL**

---

## 🚀 Quick Setup (Do This Before Running)

### Step 1 — Start XAMPP
- Open XAMPP Control Panel
- Start **Apache** and **MySQL**

### Step 2 — Create the Database
- Open browser → `http://localhost/phpmyadmin`
- Click **SQL** tab
- Copy and run the SQL script from the `Database_Setup.sql` file

### Step 3 — Open in Visual Studio
- Open `SmartExpenseTracker.sln` in Visual Studio 2019/2022
- Right-click Solution → **Manage NuGet Packages**
- Install these packages:
  - `MySql.Data` (version 8.x)
  - `ClosedXML` (version 0.102+)

### Step 4 — Run the Project
- Press `F5` or click the green ▶ button
- Default admin login:
  - **Username:** `admin`
  - **Password:** `admin123`

---

## 📁 Project Structure
```
SmartExpenseTracker/
├── Models/          → User, Category, Expense, Budget
├── Data/            → Repositories (CRUD operations)
├── Services/        → AuthService, ReportService
├── Forms/           → All UI Windows Forms
├── Helpers/         → UserSession, ThemeManager
└── Program.cs       → Entry point
```

## 🔐 Roles
| Role  | Access |
|-------|--------|
| Admin | Manage users, view all expenses, manage global categories |
| Client | Add/edit own expenses, set budgets, export to Excel |

## ✨ Features
- ✅ SHA2 password hashing
- ✅ Role-based login (Admin / Client)
- ✅ Add/Edit/Delete expenses
- ✅ Category management (global + personal)
- ✅ Budget alerts when over limit
- ✅ Daily/Weekly/Monthly summaries
- ✅ Spending prediction (3-month average)
- ✅ Export to Excel (ClosedXML)
- ✅ Dark/Light mode toggle
- ✅ Date range filtering

## 🛠️ Tech Stack
- **Language:** C# (.NET Framework 4.7.2)
- **UI:** Windows Forms
- **Database:** MySQL via XAMPP
- **Data Access:** ADO.NET + MySql.Data
- **Excel Export:** ClosedXML

---
*Built for academic submission — SmartExpense Tracker v1.0*
