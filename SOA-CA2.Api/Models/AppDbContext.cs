using Microsoft.EntityFrameworkCore;

namespace SOA_CA2.Api.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Game> Games { get; set; } = null!;
        public DbSet<Player> Players { get; set; } = null!;
        public DbSet<Tournament> Tournaments { get; set; } = null!;
        public DbSet<Registration> Registrations { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Player>().HasIndex(p => p.Email).IsUnique();
            modelBuilder.Entity<Player>().HasIndex(p => p.Gamertag).IsUnique();

            modelBuilder.Entity<Tournament>()
                .HasOne(t => t.Organiser)
                .WithMany(p => p.OrganisedTournaments)
                .HasForeignKey(t => t.OrganiserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Tournament>()
                .HasOne(t => t.Game)
                .WithMany(g => g.Tournaments)
                .HasForeignKey(t => t.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Player>()
                .Property(p => p.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Tournament>()
                .Property(t => t.Status)
                .HasConversion<string>();
        }
    }
}