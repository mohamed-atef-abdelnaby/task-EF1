using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Data;

var optionsBuilder = new DbContextOptionsBuilder<StudentSystemContext>();
optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=P01_StudentSystemDB;Trusted_Connection=True;");

using var context = new StudentSystemContext(optionsBuilder.Options);

context.Database.Migrate();


SeedData.Initialize(context);

Console.WriteLine("✅ Database created and seeded!");
