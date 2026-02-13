# 🛠️ Code Generator for Database Tables

This project is a **code generator** designed to automate the creation of **Stored Procedures**, **Database Layer**, and **Business Layer** for a specified table. It simplifies CRUD (Create, Read, Update, Delete) operations by generating the necessary boilerplate code using **Data Transfer Objects (DTOs)**. 🚀

---

## ✨ Features

- 🗂️ Automatically generates:
  - SQL **Stored Procedures** for a table
  - **Database access layer**
  - **Business layer**
- 📁 Organizes generated code in a `Main` folder
- 🔄 Supports **CRUD operations** using DTOs
- ⚙️ Configurable **database connection** through `app.config`

---

## 🏁 Getting Started

### 📝 Prerequisites

- .NET Framework (compatible version)
- Access to a SQL Server database

### ⚙️ Configuration

1. Open `app.config`.
2. Set your **database name** in the connection string:

```xml
<connectionStrings>
	<add name="ConnectionString"
		 connectionString="Server=.;Database=YourDataBasename;Trusted_Connection=True;TrustServerCertificate=True;" />
</connectionStrings>
