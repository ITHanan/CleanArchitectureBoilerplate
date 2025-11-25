using Microsoft.EntityFrameworkCore;

namespace CA.InfrastructureLayer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Add DbSet<TEntity> properties here as needed
    }
}
