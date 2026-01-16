using Microsoft.EntityFrameworkCore;
using simulasiya.Models;

namespace simulasiya.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Worker> Workers { get; set; }

    }
}
