# Kodeqa Task — Setup & Running Instructions

Follow these steps to set up your local database, populate it with test data, and run the project.

## 1️⃣ Create a Local Database

You can create a local database in two ways:

**Option A — Using Visual Studio**

1. Open *View → SQL Server Object Explorer*.
2. Expand `(localdb)\MSSQLLocalDB`.
3. Right-click **Databases → Add New Database**.
4. Enter a name for your database (e.g., `KodeqaTaskDb`) and click **OK**.

**Option B — Using Command Prompt**

```cmd
sqllocaldb create "YourDatabaseName"
```

Replace `"YourDatabaseName"` with the name you want.

---

## 2️⃣ Configure the Connection String

1. Get the connection string of the database you just created.
2. Open `appsettings.json` in the API project and replace the connection string in the `ConnectionStrings` section with your database connection string.

```json
"AppSettings": {
    "ConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=YourDatabaseName;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

---

## 3️⃣ Populate the Products Table

You have two options to add sample data:

**Option 1 — Using EF Core Seed Data**

* Open `KodeqaTaskDbContext.cs` in the `DataAccess` project.
* Uncomment the seed data code.
* When you create and apply the migration, the data will automatically be inserted into the `Products` table.

**Option 2 — Using SQL Query**

* Execute the following SQL in your database:

```sql
INSERT INTO Products (Id, Name, Description, Quantity)
VALUES
(NEWID(), 'Wireless Mouse', 'Smooth and ergonomic.', 15),
(NEWID(), 'Gaming Keyboard', 'RGB mechanical keys.', 8),
(NEWID(), 'Bluetooth Speaker', 'Compact and powerful.', 20),
(NEWID(), 'USB-C Charger', 'Fast 30W charging.', 30);
```

* Verify the data with:

```sql
SELECT * FROM Products;
```

**Note:** If you choose Option 2, first ensure your `Kodeqa_Task.DataAccess` project is set as the startup project. Then run:

```powershell
Add-Migration "MigrationName"
Update-Database
```

This will create the table before inserting the data.
Option 1 automatically adds the data when the migration is applied, so no manual insertion is required.

---

## 4️⃣ Run the Project

* Press the **Start** button in Visual Studio or press **F5**.
* The Swagger UI will open, allowing you to test all API endpoints.

---

## 5️⃣ Run Unit Tests

* Go to the **Test** menu → **Test Explorer**, or press `Ctrl + E, T`.
* All unit tests will be discovered and can be executed from there.

---

## ✅ Summary

1. Create a local database.
2. Configure the connection string in `appsettings.json`.
3. Populate the `Products` table via EF Core seed or SQL query.
4. Apply migrations and ensure the database is up to date.
5. Run the project and test the endpoints using Swagger.
6. Run unit tests via Test Explorer.

For any questions or assistance with setup, feel free to reach out — I’m happy to help!
