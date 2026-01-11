using Microsoft.EntityFrameworkCore;
using Proje.ShoppingCarts.WebAPI.Models;

namespace Proje.ShoppingCarts.WebAPI.Context;
    public sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
    }

