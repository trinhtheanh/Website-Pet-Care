using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebSitePetCare.Models;

namespace WebSitePetCare.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>  
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<PetCareGuide> PetCareGuides { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<PetImage> PetImages { get; set; }
        public DbSet<Product> Products { get; set; }

        public DbSet<ProductCategory> ProductCategories { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<FavoriteGuide> FavoriteGuides { get; set; }
        public DbSet<Comment> Comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed dữ liệu mặc định cho Category
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Chó" },
                new Category { Id = 2, Name = "Mèo" }
            );
        }
    }
}
