using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;


namespace EmployeeManagement.Data;

public class CompanyDbContext : DbContext
{
    public CompanyDbContext(
        DbContextOptions<CompanyDbContext> options
        ) : base(options)
    {
    }


    public DbSet<Employee> Employees { get; set; }

}