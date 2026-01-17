using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EmployeeService.Models;

namespace EmployeeService.Database
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions d):base(d)
        {}
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) //tight coupling
        // {
        //     optionsBuilder.UseSqlServer("Data Source=; Initial Catalog=EmpDb; Integrated Security=True; TrustServerCertificate=True; Trusted_Connection=True; MultipleActiveResultSets=True ");
        // }
        public DbSet<Employee> Employees{get; set;}
    }
}