# Practical 14 

This repository contains an ASP.NET MVC 5 application that demonstrates a database‑first workflow with Entity Framework. It implements CRUD operations for an `Employee` table, AJAX search, and pagination—matching the Practical 14 requirements.

## Features
- Employee listing with pagination (10 records per page).
- Create, edit, view details, and delete employee records.
- AJAX-powered search by employee name.
- Bootstrap-styled UI for the listing page.

## Tech Stack
- ASP.NET MVC 5 on .NET Framework 4.7.2
- Entity Framework (database-first EDMX)
- SQL Server (LocalDB by default)
- Bootstrap 5 + jQuery for UI and AJAX

## Project Structure
- `Practical_14/Controllers/EmployeeController.cs`: CRUD, pagination, and search actions.
- `Practical_14/Models/EmployeeDataModel.edmx`: Database-first model with `Employee` entity.
- `Practical_14/Views/Employee/Index.cshtml`: Listing view with pagination + AJAX search.
- `Practical_14/Views/Shared/_EmployeeList.cshtml`: Partial view for search results.

## Database Schema
Create a database named `MVCPractical14` and an `Employee` table with the following columns:

| Column | Type | Notes |
| --- | --- | --- |
| `Id` | `int` | Primary key, identity |
| `Name` | `varchar(50)` | Not null |
| `DOB` | `date` | Not null |
| `Age` | `int` | Nullable |

The default connection string is configured in `Practical_14/Web.config` and points to LocalDB.

## Running the App
1. Open `Practical_14.sln` in Visual Studio.
2. Restore NuGet packages if prompted.
3. Ensure SQL Server LocalDB is available (or update the connection string in `Practical_14/Web.config`).
4. Run the project.
5. Navigate to `/Employee` to access the listing page.

## Notes
- The project uses an EDMX model (`EmployeeDataModel.edmx`), so if you change the database schema, update the model from the database in Visual Studio.
