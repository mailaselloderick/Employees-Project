using Employee_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Employee_Assignment.Models;

namespace Employee_Assignment.Data
{
    public class EmployeeDBContext : DbContext
    {
        public EmployeeDBContext(DbContextOptions<EmployeeDBContext> options): base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> departments { get; set; }

    }
}
