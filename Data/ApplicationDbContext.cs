using Microsoft.EntityFrameworkCore;
using HRMSystem.Models;

namespace HRMSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DbSet<Salary> Salaries { get; set; }
    }
}