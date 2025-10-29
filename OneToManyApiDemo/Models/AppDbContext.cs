using Microsoft.EntityFrameworkCore;

namespace OneToManyApiDemo.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options):base(options) { }
        public DbSet<Employ> Employs { get; set; }
        public DbSet<Department> Departments { get; set; } 
    }
}
