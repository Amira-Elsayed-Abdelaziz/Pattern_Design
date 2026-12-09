using Microsoft.EntityFrameworkCore;
using Pattern_Design.Models.Domain;

namespace Pattern_Design.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category>Categories { get; set; }
    }
}
