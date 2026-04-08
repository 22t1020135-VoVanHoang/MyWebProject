using Microsoft.EntityFrameworkCore;
using SV22T1020738.Shop.Models.Account;
using SV22T1020738.Shop.Models.Catalog;
using SV22T1020738.Shop.Models.Order;
using SV22T1020738.Shop.Models.Cart;

namespace SV22T1020738.Shop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CustomerAccount> CustomerAccounts { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<SV22T1020738.Shop.Models.Order.Order> Orders { get; set; } = null!;
        public DbSet<SV22T1020738.Shop.Models.Order.OrderItem> OrderItems { get; set; } = null!;
        public DbSet<CartItemEntity> CartItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CustomerAccount>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.UserName).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Password).HasMaxLength(100).IsRequired();
                entity.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Email).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Phone).HasMaxLength(20);
                entity.Property(x => x.Address).HasMaxLength(255);

                entity.HasIndex(x => x.UserName).IsUnique();
                entity.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Unit).HasMaxLength(20);
                entity.Property(x => x.ImageUrl).HasMaxLength(500);
                entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<SV22T1020738.Shop.Models.Order.Order>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ReceiverName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Phone).HasMaxLength(20).IsRequired();
                entity.Property(x => x.Province).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Address).HasMaxLength(255).IsRequired();
                entity.Property(x => x.Note).HasMaxLength(500);
                entity.Property(x => x.OrderTime).IsRequired();
                entity.Property(x => x.Status).IsRequired();

                entity.HasMany(x => x.Items)
                      .WithOne()
                      .HasForeignKey(x => x.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SV22T1020738.Shop.Models.Order.OrderItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<CartItemEntity>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ProductName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
            });
        }
    }
}