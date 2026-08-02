# 🏥 Hospital Database Management System

A database-driven **Hospital Management System** developed using **C# Windows Forms** and **MySQL**.

The project is designed to demonstrate the practical implementation of relational database concepts through a desktop application. It provides a structured way to manage hospital-related information and integrates a graphical user interface with a MySQL database.

The project includes database documentation, SQL queries, an Entity Relationship Diagram (ERD), and a C# Windows Forms application.

---

## 📌 Project Overview

Hospitals manage a large amount of interconnected information, including patient records, user information, hospital data, rooms, and patient stays.

This project provides a centralized database-based solution for organizing and accessing this information. The C# application acts as the user interface, while MySQL is used to store and manage the data.

The application communicates with the database through SQL queries and database connectivity components.

---

## 🏗️ System Architecture

```text
┌─────────────────────────┐
│       Hospital User     │
│ Admin / Staff / User    │
└────────────┬────────────┘
             │
             ▼
┌─────────────────────────┐
│ C# Windows Forms GUI    │
│ Login and Management UI │
└────────────┬────────────┘
             │
             ▼
┌─────────────────────────┐
│ Application Logic       │
│ C# Classes and Methods  │
└────────────┬────────────┘
             │
             ▼
┌─────────────────────────┐
│ MySQL Connector         │
│ Database Connectivity   │
└────────────┬────────────┘
             │
             ▼
┌─────────────────────────┐
│ MySQL Database          │
│ Hospital Information    │
└─────────────────────────┘
```

---

## ✨ Features

* User registration
* User login
* User authentication
* Role-based user management
* Patient-related information management
* Hospital record management
* Room-related information
* Patient stay information
* Database record retrieval
* SQL query execution
* Data display through a Windows Forms interface
* Relational database management

> Keep only the features that are implemented in your final project. Remove any feature that is not available in the application.

---

## 🛠️ Technologies Used

| Technology      | Purpose                         |
| --------------- | ------------------------------- |
| C#              | Application development         |
| .NET            | Desktop application framework   |
| Windows Forms   | Graphical user interface        |
| MySQL           | Relational database management  |
| SQL             | Database queries and operations |
| MySQL Connector | C# and MySQL connectivity       |
| Visual Studio   | Development environment         |

---

## 🗃️ Database Design

The project uses a relational database to organize hospital information.

The database design includes:

* Tables
* Primary keys
* Foreign keys
* Relationships between entities
* SQL queries
* Database documentation
* Entity Relationship Diagram

The ERD helps represent how different hospital entities are connected.

Example database relationships may include:

```text
User
 │
 ├── Registers or accesses the system
 │
 ▼
Hospital Information
 │
 ├── Contains patient-related records
 │
 ├── Contains room information
 │
 └── Stores patient stay information
```

> Replace this example with the exact relationships shown in your project ERD.

---

## 📂 Project Structure

The repository should be organized similarly to this:

```text
Hospital-Database-Management-System/
│
├── HospitalManagementSystem/
│   ├── Forms/
│   ├── Models/
│   ├── Database/
│   ├── Program.cs
│   └── HospitalManagementSystem.csproj
│
├── database/
│   ├── hospital_database.sql
│   └── sample-data.sql
│
├── documentation/
│   ├── Database-Documentation.pdf
│   └── ERD.png
│
├── screenshots/
│   ├── login-page.png
│   ├── registration-page.png
│   ├── dashboard.png
│   └── patient-records.png
│
├── README.md
├── .gitignore
└── LICENSE
```

> Keep the original project folder names if they are different.

---

## ⚙️ Requirements

Install the following software:

* Visual Studio 2022 or later
* .NET SDK or the required .NET Framework version
* MySQL Server
* MySQL Workbench or phpMyAdmin
* MySQL Connector/NET

When installing Visual Studio, select:

```text
.NET desktop development
```

---

## 🚀 Installation and Setup

### Step 1: Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/Hospital-Database-Management-System.git
```

Or download the repository as a ZIP file and extract it.

---

### Step 2: Open the Project

Open the solution file:

```text
HospitalManagementSystem.sln
```

If no solution file is available:

1. Open Visual Studio.
2. Select **Open a project or solution**.
3. Select the project folder or `.csproj` file.

---

### Step 3: Install Required Packages

Open:

```text
Tools → NuGet Package Manager → Manage NuGet Packages for Solution
```

Install the MySQL connector package used by the project.

For example:

```text
MySql.Data
```

If the package is already included, restore the project dependencies.

---

### Step 4: Create the Database

Open MySQL Workbench or phpMyAdmin.

Create a database using the name defined in the project.

Example:

```sql
CREATE DATABASE hospital_management_db;
```

---

### Step 5: Import the SQL File

1. Open MySQL Workbench.
2. Select the database.
3. Open the SQL file from:

```text
database/hospital_database.sql
```

4. Run the SQL script.

The script should create:

* Database tables
* Primary keys
* Foreign keys
* Relationships
* Required sample records

---

### Step 6: Configure the Database Connection

Find the database connection string in the C# project.

It may be located in:

```text
App.config
```

or:

```text
Program.cs
```

or:

```text
DatabaseConnection.cs
```

Example:

```csharp
string connectionString =
    "Server=localhost;" +
    "Database=hospital_management_db;" +
    "Uid=root;" +
    "Pwd=YOUR_PASSWORD;";
```

Update the following values:

* Server
* Database name
* MySQL username
* MySQL password

Do not upload your real password to GitHub.

---

### Step 7: Build the Application

In Visual Studio:

```text
Build → Build Solution
```

Fix any missing package or connection configuration before running the application.

---

### Step 8: Run the Application

Press:

```text
F5
```

Or select:

```text
Debug → Start Debugging
```

The Windows Forms application should open.

---

## 🖼️ Screenshots

Create a folder:

```text
screenshots/
```

Add screenshots with clear names:

```text
screenshots/
├── login-page.png
├── registration-page.png
├── dashboard.png
├── user-management.png
├── patient-records.png
├── room-information.png
└── database-output.png
```

Add the screenshots to the README:

```md
## 🔐 Login Screen

![Login Screen](screenshots/login-page.png)

## 📊 Main Dashboard

![Dashboard](screenshots/dashboard.png)

## 🧑‍⚕️ Patient Records

![Patient Records](screenshots/patient-records.png)
```

---

## 📊 Entity Relationship Diagram

Add the ERD image to:

```text
documentation/ERD.png
```

Display it in the README:

```md
## 🗃️ Entity Relationship Diagram

![Hospital Database ERD](documentation/ERD.png)
```

If the ERD is in PDF format, also export it as PNG or JPG so it can be displayed directly on GitHub.

---

## 🧠 Concepts Demonstrated

This project demonstrates:

* Relational database design
* Entity Relationship Diagrams
* Primary and foreign keys
* Database relationships
* SQL queries
* Database normalization
* C# and MySQL connectivity
* Windows Forms development
* Desktop application development
* CRUD operations
* Data management

---

## 🔮 Future Improvements

Possible future improvements include:

* Doctor management
* Appointment scheduling
* Patient medical history
* Prescription management
* Billing and payment management
* Role-based access control
* Advanced search functionality
* Report generation
* Data backup and recovery
* Improved password security
* Audit logs
* Dashboard analytics

---

## 👨‍💻 Author

**Abdullah Ramzan**

Computer Science Student | Software Developer

---

## 📄 License

This project is available for educational and learning purposes.

You may add the MIT License if you want to allow others to use, modify, and distribute the project with proper attribution.

