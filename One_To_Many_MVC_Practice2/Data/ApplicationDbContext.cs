using Microsoft.EntityFrameworkCore;
using One_To_Many_MVC_Practice2.Models;

namespace One_To_Many_MVC_Practice2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

         
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            );

           
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    EmployeeId = 1,
                  Name = "Rohan",
                    Branch = "Pune",
                    Salary = 60000,
                    DepartmentId = 1
                },
                new Employee
                {
                    EmployeeId = 2,
                   Name = "Sneha",
                    Branch = "Chennai",
                    Salary = 55000,
                    DepartmentId = 1
                },
                new Employee
                {
                    EmployeeId = 3,
                  Name = "Amit",
                    Branch = "Hyderabad",
                    Salary = 50000,
                    DepartmentId = 2
                },
                new Employee
                {
                    EmployeeId = 4,
                   Name = "Deepa",
                    Branch = "Delhi",
                    Salary = 65000,
                    DepartmentId = 3
                },
                new Employee
                {
                    EmployeeId = 5,
                   Name = "Charan",
                    Branch = "Pune",
                    Salary = 70000,
                    DepartmentId = 1
                }
            );
        }
    }
}
