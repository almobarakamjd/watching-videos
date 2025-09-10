using Microsoft.EntityFrameworkCore;

namespace mvc_new.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<mvc_new.Models.Category> Categories { get; set; }
        public DbSet<mvc_new.Models.Employee> Employees { get; set; }
    }
}
