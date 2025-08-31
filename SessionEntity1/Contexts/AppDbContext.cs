using Microsoft.EntityFrameworkCore;
using SessionEntity1.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionEntity1.Contexts
{
    internal class AppDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasKey(" EmpId");
            modelBuilder.Entity<Employee>().HasKey(nameof(Employee.EmpId));
            modelBuilder.Entity<Employee>().Property(e => e.EmpId);
            modelBuilder.Entity<Employee>().Property(e => e.Name)
                .IsRequired().HasColumnType("varchar")
                .HasColumnName("EmployeeName")
                .HasMaxLength(50);
        }
        public AppDbContext(): base()
        { 
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server\\SQLEXPRESS03;Database=AppQ03;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}
