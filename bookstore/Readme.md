## Create a new razor project


```bash
dotnet new webapp -n BookStoreRazor
```
- `dotnet new webapp`	Razor Pages
- `dotnet new mvc`	MVC
- `dotnet new webapi`	Web API
- `dotnet new blazor`	Blazor Web App
- `dotnet new console`	Console Application
- `dotnet new classlib`	Class Library

## Run the project

```bash
dotnet run
# Watch mode
dotnet watch run
```

## Installing Packges (VsCode)
##### Option 1: Using CLI 

This will read the `.csproj` file and download all the packages from NuGet.

```bash
dotnet restore
```

##### Option 2: Build the Project

If packages are missing, .NET will automatically restore them first.

```bash
dotnet build
```

## Entity Framework Core Commands

##### Install EF tools

Install the EF tools globally first
```bash
dotnet tool install --global dotnet-ef
```
##### Generate Migration 
```bash
dotnet ef migrations add AddCategoryToDb
```

##### List all migrations and their status (applied or pending)

```bash
dotnet ef migrations list
```

##### Run Migration

```bash
dotnet ef database update
````

## SQL Setting up
##### Switch to SQLite (Easiest for learning)
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version=8.0
```


## Terminal with sqlite3 CLI

##### Install if not present
sudo apt install sqlite3

##### Open the database
cd /home/ghost/Desktop/ghost/dotnet/BookStoreRazor
sqlite3 BookStoreRazor.db

```sql
-- List all tables
.tables

-- See migration history
SELECT * FROM __EFMigrationsHistory;

-- See your Categories data
SELECT * FROM Categories;

-- See table schema
.schema Categories

-- Exit
.quit
```