# Medical Stock Inventory Management System

A basic college-level full-stack project using ASP.NET Core MVC, C#, Entity Framework Core and SQL Server.

## Included features
- 50 sample medicines seeded automatically
- Add, view, edit and delete medicines (CRUD)
- Search by medicine name, category or batch number
- Dashboard statistics
- Expiry tracking
- Expired medicine detection
- Expiry notification for medicines with 30 days or less remaining
- Low-stock notification at quantity 10 or less
- Out-of-stock notification at quantity 0
- Alerts page / notification center

## Requirements
- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB (or another SQL Server instance)

## Run
1. Open `MedicalInventorySystem.sln` in Visual Studio.
2. Restore NuGet packages.
3. Check `appsettings.json` and change the connection string if necessary.
4. Run with F5.
5. The database `MedicalInventoryDb` is created automatically on the first run and 50 sample records are inserted.

## Default SQL Server connection
`Server=(localdb)\\MSSQLLocalDB;Database=MedicalInventoryDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

## Alert rules
- Expired: expiry date is before today.
- Expiring Soon: expiry date is today through the next 30 days.
- Low Stock: quantity 1 through 10.
- Out of Stock: quantity 0.

The project intentionally avoids enterprise complexity such as role management, billing, purchase orders, audit trails and external email/SMS services.
