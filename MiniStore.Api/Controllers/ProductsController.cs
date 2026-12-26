using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Data;
using MiniStore.Api.Models;
using MiniStore.Api.DTOs.Products;
namespace MiniStore.Api.Controllers;
[ApiController,Route("api/[controller]")]
public class ProductsController(MiniStoreDbContext db) : ControllerBase {
 static ProductResponseDto Map(Product p)=>new(p.Id,p.Name,p.Description,p.Price,p.ImageUrl);
 [HttpGet] public async Task<ActionResult<List<ProductResponseDto>>> GetAll()=> await db.Products.OrderBy(p=>p.Id).Select(p=>new ProductResponseDto(p.Id,p.Name,p.Description,p.Price,p.ImageUrl)).ToListAsync();
 [HttpGet("{id:int}")] public async Task<ActionResult<ProductResponseDto>> Get(int id) { var p=await db.Products.FindAsync(id); return p is null ? NotFound() : Ok(Map(p)); }
 [HttpPost] public async Task<ActionResult<ProductResponseDto>> Create(CreateProductDto dto) { var p=new Product(); Apply(p,dto); db.Products.Add(p); await db.SaveChangesAsync(); return CreatedAtAction(nameof(Get),new {id=p.Id},Map(p)); }
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,UpdateProductDto dto) { var p=await db.Products.FindAsync(id); if(p is null)return NotFound(); Apply(p,dto); await db.SaveChangesAsync(); return Ok(Map(p)); }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { var p=await db.Products.FindAsync(id); if(p is null)return NotFound(); if(await db.OrderItems.AnyAsync(i=>i.ProductId==id))return Conflict(new {message="Product belongs to an existing order."}); db.Products.Remove(p); try {await db.SaveChangesAsync();} catch(DbUpdateException){return Conflict(new {message="Product belongs to an existing order."});} return NoContent(); }
 static void Apply(Product p,CreateProductDto d){p.Name=d.Name;p.Description=d.Description;p.Price=decimal.Round(d.Price,2);p.ImageUrl=d.ImageUrl;}
}
