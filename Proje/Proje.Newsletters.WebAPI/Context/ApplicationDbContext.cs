using Microsoft.EntityFrameworkCore;
using Proje.Newsletters.WebAPI.Models;

namespace Proje.Newsletters.WebAPI.Context;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Subscriber> Subscribers { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Subscriber>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
}
