using backEnd.Model;
using Microsoft.EntityFrameworkCore;

namespace backEnd.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<products> proc => Set<products>();
    }
}
