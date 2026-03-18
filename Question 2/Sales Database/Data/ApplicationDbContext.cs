using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Sales_Database.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales_Database.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Customers> customers { get; set; }
        public DbSet<Products> products { get; set; }
        public DbSet<Sales> Sales { get; set; }
        public DbSet<Stores> Stores { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);


            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS04;Initial Catalog=Test_2;Integrated Security=True;" +
                "Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;" +
                "Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Products>().Property(p => p.Description)
               .HasDefaultValue("No descrription");

            modelBuilder.Entity<Sales>().Property(s => s.Date)
                .HasDefaultValueSql("GetDate()");
        }

    }

}
