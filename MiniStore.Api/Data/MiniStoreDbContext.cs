using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Models;
namespace MiniStore.Api.Data;
public class MiniStoreDbContext(DbContextOptions<MiniStoreDbContext> options) : DbContext(options) {
 public DbSet<Product> Products => Set<Product>(); public DbSet<Order> Orders => Set<Order>(); public DbSet<OrderItem> OrderItems => Set<OrderItem>();
 protected override void OnModelCreating(ModelBuilder b) {
 b.Entity<Product>().Property(x=>x.Price).HasPrecision(18,2);
 b.Entity<Order>().Property(x=>x.TotalAmount).HasPrecision(18,2);
 b.Entity<OrderItem>().Property(x=>x.Price).HasPrecision(18,2);
 b.Entity<OrderItem>().HasOne<Product>().WithMany().HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Restrict);
 b.Entity<Order>().HasMany(x=>x.Items).WithOne().HasForeignKey(x=>x.OrderId);
 b.Entity<Product>().HasData(new Product { Id = 1, Name = "Laptop", Description = "Portable computer for work and study", Price = 550m, ImageUrl = "/images/laptop.svg" },
new Product { Id = 2, Name = "Wireless Mouse", Description = "Compact wireless mouse", Price = 15m, ImageUrl = "/images/mouse.svg" },
new Product { Id = 3, Name = "Keyboard", Description = "Comfortable wired keyboard", Price = 25m, ImageUrl = "/images/keyboard.svg" },
new Product { Id = 4, Name = "Headphones", Description = "Over-ear headphones", Price = 35m, ImageUrl = "/images/headphones.svg" },
new Product { Id = 5, Name = "Smart Watch", Description = "Everyday activity watch", Price = 65m, ImageUrl = "/images/watch.svg" });
 }
}
