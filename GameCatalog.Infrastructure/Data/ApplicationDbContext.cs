using GameCatalog.Infrastructure.Data.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Game> Games { get; set; } = null!;

        public DbSet<Genre> Genres { get; set; } = null!;

        public DbSet<Developer> Developers { get; set; } = null!;

        public DbSet<Platform> Platforms { get; set; } = null!;

        public DbSet<GamePlatform> GamePlatforms { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<GamePlatform>()
                .HasKey(gp => new
                {
                    gp.GameId,
                    gp.PlatformId
                });
        }
    }
}
