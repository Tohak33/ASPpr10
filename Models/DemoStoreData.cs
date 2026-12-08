using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace para.Models;

internal static class DemoStoreData
{
    internal static async Task InitializeAsync(Practos2AspContext db)
    {
        var connection = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        if (connection.DataSource != @"(localdb)\MSSQLLocalDB" || connection.InitialCatalog != "ParaPr12Demo")
            throw new InvalidOperationException("Демонстрационные данные можно подготовить только в базе ParaPr12Demo на LocalDB.");

        await db.Database.EnsureCreatedAsync();
        if (await db.Roles.AnyAsync() || await db.Products.AnyAsync())
        {
            Console.WriteLine("Демонстрационная база уже подготовлена.");
            return;
        }

        db.Roles.AddRange(new Role { RoleName = "Admin" }, new Role { RoleName = "User" });
        var laptops = new Category { CategoryName = "Ноутбуки" };
        db.Products.AddRange(
            new Product { Category = laptops, ProductName = "Ноутбук 15", Price = 85000m, StockQuantity = 7 },
            new Product { Category = laptops, ProductName = "Ноутбук 13", Price = 63000m, StockQuantity = 0 });

        await db.SaveChangesAsync();
        Console.WriteLine("Демонстрационная база ParaPr12Demo подготовлена.");
    }
}
