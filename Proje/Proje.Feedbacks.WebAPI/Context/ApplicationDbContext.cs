using Microsoft.EntityFrameworkCore;
using Proje.Feedbacks.WebAPI.Models;

namespace Proje.Feedbacks.WebAPI.Context;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Feedback> Feedbacks { get; set; }
}
