using Course_and_Section_Management_API.Model;
using Microsoft.EntityFrameworkCore;

namespace Course_and_Section_Management_API.EF;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions <AppDbContext> options) : base(options)
    {
    }
    public DbSet<Course>  Courses { get; set; }
    public DbSet<Section>  Sections { get; set; }
}