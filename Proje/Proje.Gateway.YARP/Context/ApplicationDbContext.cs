using Microsoft.EntityFrameworkCore;
using Proje.Gateway.YARP.Models;

namespace Proje.Gateway.YARP.Context
{
    public sealed class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        { }
        public DbSet<User> Users { get; set; }
    }
}
