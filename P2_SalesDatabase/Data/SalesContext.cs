using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace P02_SalesDatabase.Data
{
    public class SalesContext : DbContext
    {
        public SalesContext(DbContextOptions<SalesContext> options) : base(options) { }
        public SalesContext() { }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Store> Stores { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=P02_SalesDB;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(e => e.Email)
                      .HasMaxLength(80)
                      .IsUnicode(false);
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.Name)
                      .HasMaxLength(50)
                      .IsUnicode(true);
            });

            modelBuilder.Entity<Store>(entity =>
            {
                entity.Property(e => e.Name)
                      .HasMaxLength(80)
                      .IsUnicode(true);
            });

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.Property(e => e.Date)
                      .HasDefaultValueSql("GETDATE()"); // Bonus: default value from DB
            });
        }
    }
}
