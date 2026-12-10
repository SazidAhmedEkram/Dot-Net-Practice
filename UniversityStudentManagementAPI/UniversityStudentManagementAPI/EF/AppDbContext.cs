using Microsoft.EntityFrameworkCore;
using UniversityStudentManagementAPI.Model;

namespace UniversityStudentManagementAPI.EF;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Student> students { get; set; }
    public DbSet<StudentProfile> studentProfiles { get; set; }
}