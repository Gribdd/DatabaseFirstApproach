# 📦 Database-First Approach in .NET 8 with MySQL  

This project demonstrates how to use the **Database-First approach** with **Entity Framework Core** in **.NET 8**, generating models and a `DbContext` directly from an existing MySQL database.  

---

## 🚀 Tech Stack  
- **.NET 8**  
- **Entity Framework Core**  
- **Pomelo.EntityFrameworkCore.MySql** (MySQL provider for EF Core)  
- **MySQL** (schema imported from `pos_database.sql`)  

---

## ⚙️ Setup & Installation  

### 1. Clone the Repository  
```bash
git clone https://github.com/Gribdd/DatabaseFirstApproach.git
cd DatabaseFirstApproach
```

### 2. Import the Database Schema  
Open MySQL shell or Workbench, then run:  
```sql
SOURCE path/to/sql_dump_file.sql;
```

### 3. Install EF Core Tools CLI 
If you haven’t already:  
```bash
dotnet tool install --global dotnet-ef
```

### 4. Scaffold the Models  
Run the following command inside your project folder:  
```bash
dotnet ef dbcontext scaffold "Server=localhost;Port=3306;Database=db_name;User=your_username;Password=your_password;" Pomelo.EntityFrameworkCore.MySql -o Models
```

This generates:  
- **DbContext** (database connection and mapping)  
- **Models** (entity classes for each table)  

---

## 📂 Project Structure  

```
DatabaseFirstApproach/
│── Models/              # Auto-generated entity classes
│── DatabaseFirstApproach.csproj
│── Program.cs
│── README.md
```

---

## 🛠️ Usage  

- Update your **connection string** in `Program.cs` or `appsettings.json`.  
- Use the generated **DbContext** to query the database with LINQ.  

Example:  
```csharp
using (var context = new ArsenesoKoinoniaContext())
{
    var products = context.Products.ToList();
    foreach (var product in products)
    {
        Console.WriteLine(product.Name);
    }
}
```

---

## 📖 Reference  

- [Mastering Entity Framework Database-First in C# (.NET 8)](https://kenslearningcurve.com/tutorials/mastering-entity-framework-database-first-in-c/) — Kens Learning Curve  

---

## 👨‍💻 Author  
Developed by **Allen Joseph Lozada**  

