using Microsoft.EntityFrameworkCore;

namespace Origin_Store.Models
{
    public class DatabaseConnection : DbContext
    {
        public DatabaseConnection(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Admin> Admin { get; set; }

        public DbSet<Products> Products { get; set; }

        public DbSet<Registion> Registion { get; set; }    
    }
}
