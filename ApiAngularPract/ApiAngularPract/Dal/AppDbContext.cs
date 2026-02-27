using ApiAngularPract.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAngularPract.Dal
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

      public DbSet<Product> products { get; set; }
    }
}
