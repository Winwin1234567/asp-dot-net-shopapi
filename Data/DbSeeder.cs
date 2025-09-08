
using ShopApi.Models;

namespace ShopApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new Category { Name = "Electronics" },
                new Category { Name = "Clothing" },
                new Category { Name = "Food" }
            );
            db.SaveChanges();
        }

        if (!db.Products.Any())
        {
            db.Products.AddRange(
                new Product { Name = "Laptop", CategoryId = 1, CostPrice = 500, SellingPrice = 700, Stock = 10 },
                new Product { Name = "T-Shirt", CategoryId = 2, CostPrice = 10, SellingPrice = 20, Stock = 50 }
            );
            db.SaveChanges();
        }

        if (!db.Customers.Any())
        {
            db.Customers.Add(new Customer { Name = "Default Customer" });
            db.SaveChanges();
        }
    }
}
