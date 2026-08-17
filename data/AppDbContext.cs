using Course1.Models;
using Microsoft.EntityFrameworkCore;

namespace Course1.Data;

public class AppDbContextSQL(DbContextOptions<AppDbContextSQL> options) : DbContext(options)
{
    public DbSet<WeatherForecast> WeatherForecasts { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WeatherForecast>()
            .Property(f => f.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<User>()
            .Property(f => f.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<User>()
            .HasIndex(f => f.Email)
            .IsUnique();
    }
}