using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Data;

var optionsBuilder = new DbContextOptionsBuilder<SalesContext>();
optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=P02_SalesDB;Trusted_Connection=True;");

using var context = new SalesContext(optionsBuilder.Options);

context.Database.Migrate();
SeedData.Initialize(context);

Console.WriteLine("✅ Sales Database created and seeded!");
