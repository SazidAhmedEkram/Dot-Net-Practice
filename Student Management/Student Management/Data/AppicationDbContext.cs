using Microsoft.EntityFrameworkCore;
using Student_Management.Models;

namespace Student_Management.Data;

public class AppicationDbContext : DbContext
{
        public AppicationDbContext(DbContextOptions<AppicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Student { set; get; } 
}
    