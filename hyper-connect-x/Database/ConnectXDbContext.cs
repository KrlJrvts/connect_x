using Microsoft.EntityFrameworkCore;
using static Database.GameStateEntity;
using static Database.PlayerEntity;
using static Database.GameConfigEntity;

namespace Database;


public class ConnectXDbContext : DbContext
{
    public DbSet<GameConfigEntity> GameConfigEntities => Set<GameConfigEntity>();
    public DbSet<GameStateEntity> GameStateEntities => Set<GameStateEntity>();
    public DbSet<PlayerEntity> PlayerEntities => Set<PlayerEntity>();
    
    public ConnectXDbContext(DbContextOptions<ConnectXDbContext> options) : base(options) {}


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameConfigEntity>()
            .HasIndex(x => x.Name).IsUnique();
        
        modelBuilder.Entity<GameStateEntity>()
            .HasIndex(x => x.SaveName).IsUnique();

        modelBuilder.Entity<GameStateEntity>()
            .Property(x => x.BoardJson)
            .HasColumnType("TEXT");
        
        //modelBuilder.Entity<PlayerEntity>()
          //  .HasIndex(x => x.Name).IsUnique();
    }
}