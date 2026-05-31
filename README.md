# Music Studio Reservation Management System

A complete desktop-based Music Studio Reservation Management System developed using **C# Windows Forms (.NET Framework)** and **SQL Server**.

This system allows administrators and customers to manage:

* Studio reservations
* Instrument hiring
* Instrument returns
* Customer management
* Employee management
* Login authentication
* Password hashing security
* Session reminders
* Analytics and reports

---

# Technologies Used

* C#
* Windows Forms (WinForms)
* SQL Server
* ADO.NET
* SHA256 Password Hashing
* Visual Studio

---

# Features

## Admin Features

* Admin Login Authentication
* Customer Management
* Employee Management
* Instrument Management
* Reservation Management
* Hire Management
* Analytics Dashboard
* Create Login Accounts
* Delete Login Accounts
* Logout System

---

## Customer Features

* Customer Login Authentication
* Reserve Studio Sessions
* Hire Instruments
* Return Instruments
* Automatic Penalty Calculation
* View Reservations
* View Instrument Hires
* Session Reminder Notifications
* Logout System

---

# Security Features

* SHA256 Password Hashing
* Role-Based Authentication
* Form Validation
* SQL Parameterized Queries
* Session Management

---

# Database Setup

## Step 1 — Open SQL Server Management Studio

Open:

* SQL Server Management Studio (SSMS)

Connect to your local SQL Server instance.

---

## Step 2 — Create Database

Create a database named:

```sql
StudioDatabase
```

---

## Step 3 — Import SQL File

Inside the project folder:

```text
Databases/StudioDatabase.sql
```

Open the SQL file and execute it in SQL Server Management Studio.

This will automatically create:

* Tables
* Relationships
* Sample Data
* Login Credentials

---

# Default Login Credentials

## Admin Login

```text
Username: Emp001
Password: Admin
Role: Admin
```

---

## Customer Login

```text
Username: Emp002
Password: abc123
Role: Customer
```

---

# How to Run the Project

## Step 1

Open the solution file:

```text
Music_Studio_Reservation_Management_System.sln
```

using:

* Visual Studio 2019 or later

---

## Step 2

Restore NuGet packages if required.

---

## Step 3

Ensure SQL Server is running.

---

## Step 4

Update the connection string if needed.

Connection string used:

```csharp
Data Source=localhost;
Initial Catalog=StudioDatabase;
Integrated Security=True;
TrustServerCertificate=True;
```

---

## Step 5

Press:

```text
F5
```

to run the application.

---

# Project Structure

```text
Music_Studio/
│
├── Databases/
│   └── StudioDatabase.sql
│
├── Forms/
├── Properties/
├── App.config
├── Program.cs
└── README.md
```

---

# Password Hashing

All passwords are stored using SHA256 hashing for improved security.

---

# Future Improvements

* Online payment integration
* Email notifications
* Cloud database hosting
* Multi-branch management
* Mobile application support

---

# Author

Savan Rajakaruna

---

# License

This project is developed for educational and client-based purposes.
