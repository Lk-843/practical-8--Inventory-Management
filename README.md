# Inventory Management System

A simple ASP.NET Web Forms application built with C#, ADO.NET, and SQL Server. It demonstrates CRUD (Create, Read, Update, Delete) operations for product inventory.

## Features

- Add a new product.
- View all products in a GridView.
- Select a product to load its details into the form for editing.
- Update product details.
- Delete a product.
- SQL Server database setup script with sample records.

## Technologies

- C#
- ASP.NET Web Forms
- .NET Framework 4.8
- ADO.NET (`System.Data.SqlClient`)
- Microsoft SQL Server

## Project structure

```text
Inventory-Management/
├── Database/
│   └── InventoryDB.sql
├── Models/
│   └── Product.cs
├── Data/
│   └── InventoryRepository.cs
├── Styles/
│   └── site.css
├── Inventory.aspx
├── Inventory.aspx.cs
├── Inventory.aspx.designer.cs
├── Web.config.example
├── .gitignore
└── README.md
```

## Database setup

1. Open SQL Server Management Studio (SSMS).
2. Open and execute `Database/InventoryDB.sql`.
3. The script creates the `InventoryDB` database and `Products` table, then inserts sample products.

The `Products` table contains:

| Column | Type | Description |
|---|---|---|
| ProductId | INT, primary key, identity | Unique product ID |
| ProductName | VARCHAR(100) | Product name |
| Category | VARCHAR(50) | Product category |
| Price | DECIMAL(10,2) | Product price |
| Quantity | INT | Available quantity |

## Run in Visual Studio

1. Install Visual Studio with the **ASP.NET and web development** workload.
2. Create an **ASP.NET Web Application (.NET Framework)** project using the **Web Forms** template and C#.
3. Target .NET Framework 4.8.
4. Add the files from this repository to the project, keeping the folder structure.
5. Copy the connection string from `Web.config.example` into your project's `Web.config`.
6. Replace `YOUR_SERVER_NAME` with your SQL Server instance name.
7. Make sure the project namespace is `Practical_08_Inventory_Management`, or update the namespaces and the page's `Inherits` attribute consistently.
8. Set `Inventory.aspx` as the start page and run the project.

## Connection string

The example uses Windows Authentication:

```xml
<add name="InventoryDB"
     connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

Use the authentication method configured on your own SQL Server. Do not commit passwords or private connection details to GitHub.

## CRUD workflow

- **Create:** Enter product name, category, price, and quantity, then click **Add Product**.
- **Read:** The GridView displays all products when the page loads.
- **Update:** Click **Edit** in a product row, change the form values, then click **Update Product**.
- **Delete:** Click **Delete** in a product row.

## Notes

- This is an ASP.NET Web Forms project for the .NET Framework, not ASP.NET Core.
- `Web.config` is ignored by Git; use `Web.config.example` as the safe template.
- The supplied practical focuses on ADO.NET CRUD operations and does not include authentication, role management, or advanced stock tracking.
