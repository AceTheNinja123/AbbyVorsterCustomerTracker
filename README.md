# AbbyVorsterCustomerTracker

## Overview

This is an ASP.NET Core MVC application for tracking customer information. It stores customers in SQL Server using Entity Framework Core.

## Features

- Add, edit, view, and delete customers
- Required validation for customer name and address
- Optional contact email validation
- Filtering by name and VAT number
- Sorting and paging in the list view (10 entries per page)

## Setup

1. Open the project in Visual Studio or VS Code.
2. Ensure SQL Server is available locally.
3. Update `appsettings.json` if you need a different connection string.
4. Run the `database-init.sql` script against SQL Server to create the database and table.

## Run the application

From the project directory:

```powershell
dotnet restore
dotnet run
```

Open `http://localhost:500` or the URL shown in the terminal.

## Seed data

This application seeds sample customers automatically when the database is first created.

## Database script

The `database-init.sql` file creates the `AbbyVorsterCustomerTrackerDb` database and `Customers` table.
