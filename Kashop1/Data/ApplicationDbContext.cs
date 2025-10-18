using Kashop1.Models;
using Microsoft.EntityFrameworkCore;
namespace Kashop1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer ("Server=.;Database=Kashop1;Trusted_Connection=True;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category  { Id = 1, Name = "Mobile"},
                new Category  { Id = 2, Name = "Tablets"},
                new Category  { Id = 3, Name = "Laptop"}
                );
        }
    }
}
