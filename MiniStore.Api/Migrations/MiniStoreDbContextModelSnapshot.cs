using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniStore.Api.Data;
using MiniStore.Api.Models;
namespace MiniStore.Api.Migrations;
[DbContext(typeof(MiniStoreDbContext))]
public class MiniStoreDbContextModelSnapshot : ModelSnapshot {
 protected override void BuildModel(ModelBuilder b) {
 b.HasAnnotation("ProductVersion","10.0.0").HasAnnotation("Relational:MaxIdentifierLength",63); b.UseIdentityByDefaultColumns();
 b.Entity<Product>(e=>{e.ToTable("Products");e.HasKey(x=>x.Id);e.Property(x=>x.Id).ValueGeneratedOnAdd().HasColumnType("integer");e.Property(x=>x.Name).IsRequired().HasColumnType("text");e.Property(x=>x.Description).IsRequired().HasColumnType("text");e.Property(x=>x.ImageUrl).IsRequired().HasColumnType("text");e.Property(x=>x.Price).HasPrecision(18,2).HasColumnType("numeric(18,2)");e.HasData(new Product { Id = 1, Name = "Laptop", Description = "Portable computer for work and study", Price = 550m, ImageUrl = "/images/laptop.svg" },
new Product { Id = 2, Name = "Wireless Mouse", Description = "Compact wireless mouse", Price = 15m, ImageUrl = "/images/mouse.svg" },
new Product { Id = 3, Name = "Keyboard", Description = "Comfortable wired keyboard", Price = 25m, ImageUrl = "/images/keyboard.svg" },
new Product { Id = 4, Name = "Headphones", Description = "Over-ear headphones", Price = 35m, ImageUrl = "/images/headphones.svg" },
new Product { Id = 5, Name = "Smart Watch", Description = "Everyday activity watch", Price = 65m, ImageUrl = "/images/watch.svg" });});
 b.Entity<Order>(e=>{e.ToTable("Orders");e.HasKey(x=>x.Id);e.Property(x=>x.Id).ValueGeneratedOnAdd().HasColumnType("integer");e.Property(x=>x.CustomerName).IsRequired().HasColumnType("text");e.Property(x=>x.Phone).IsRequired().HasColumnType("text");e.Property(x=>x.Address).IsRequired().HasColumnType("text");e.Property(x=>x.OrderDate).HasColumnType("timestamp with time zone");e.Property(x=>x.TotalAmount).HasPrecision(18,2).HasColumnType("numeric(18,2)");e.HasMany(x=>x.Items).WithOne().HasForeignKey(x=>x.OrderId).OnDelete(DeleteBehavior.Cascade);});
 b.Entity<OrderItem>(e=>{e.ToTable("OrderItems");e.HasKey(x=>x.Id);e.Property(x=>x.Id).ValueGeneratedOnAdd().HasColumnType("integer");e.Property(x=>x.OrderId).HasColumnType("integer");e.Property(x=>x.ProductId).HasColumnType("integer");e.Property(x=>x.Quantity).HasColumnType("integer");e.Property(x=>x.Price).HasPrecision(18,2).HasColumnType("numeric(18,2)");e.HasIndex(x=>x.OrderId);e.HasIndex(x=>x.ProductId);e.HasOne<Product>().WithMany().HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Restrict);});
 }
}
