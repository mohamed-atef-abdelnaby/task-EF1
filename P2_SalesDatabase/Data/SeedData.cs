using System;
using System.Linq;
using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data
{
    public static class SeedData
    {
        public static void Initialize(SalesContext context)
        {
            if (context.Products.Any()) return;

            var products = new[]
            {
                new Product { Name = "Laptop", Quantity = 10, Price = 15000 },
                new Product { Name = "Phone", Quantity = 20, Price = 8000 }
            };

            var customers = new[]
            {
                new Customer { Name = "Mohamed", Email = "mohamed@example.com", CreaditCardNumber = "1234-5678-9012" },
                new Customer { Name = "Atef", Email = "atef@example.com", CreaditCardNumber = "9876-5432-1098" }
            };

            var stores = new[]
            {
                new Store { Name = "Cairo Store" },
                new Store { Name = "Alex Store" }
            };

            context.Products.AddRange(products);
            context.Customers.AddRange(customers);
            context.Stores.AddRange(stores);
            context.SaveChanges();

            var sales = new[]
            {
                new Sale { ProductId = products[0].ProductId, CustomerId = customers[0].CustomerId, StoreId = stores[0].StoreId, Date = DateTime.Now },
                new Sale { ProductId = products[1].ProductId, CustomerId = customers[1].CustomerId, StoreId = stores[1].StoreId, Date = DateTime.Now }
            };

            context.Sales.AddRange(sales);
            context.SaveChanges();
        }
    }
}
