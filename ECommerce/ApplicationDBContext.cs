using Microsoft.EntityFrameworkCore;

namespace ECommerce
{
    public class ApplactionDBContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductSubImg> ProductSubImgs { get; set; }
        public DbSet<ProductColor> productColors { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog = ECommerce519;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ProductColor>()
                .HasKey(pc => new { pc.ProductId, pc.Color });

            modelBuilder.Entity<ProductSubImg>()
                .HasKey(pc => new { pc.ProductId, pc.SubImg });
        }
    }
}
