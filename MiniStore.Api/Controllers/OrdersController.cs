using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Data;
using MiniStore.Api.Models;
using MiniStore.Api.DTOs.Orders;
namespace MiniStore.Api.Controllers;
[ApiController,Route("api/[controller]")]
public class OrdersController(MiniStoreDbContext db) : ControllerBase {
 [HttpPost] public async Task<ActionResult<OrderResponseDto>> Create(CreateOrderDto dto){
 if(dto.Items.Count==0)return BadRequest(new {message="Order cannot be empty."});
 var ids=dto.Items.Select(i=>i.ProductId).Distinct().ToList();
 var products=await db.Products.Where(p=>ids.Contains(p.Id)).ToDictionaryAsync(p=>p.Id);
 if(products.Count!=ids.Count)return BadRequest(new {message="One or more products do not exist."});
 var order=new Order{CustomerName=dto.CustomerName,Phone=dto.Phone,Address=dto.Address,OrderDate=DateTime.UtcNow};
 foreach(var item in dto.Items){var p=products[item.ProductId];order.Items.Add(new OrderItem{ProductId=p.Id,Quantity=item.Quantity,Price=p.Price});}
 order.TotalAmount=order.Items.Sum(i=>i.Price*i.Quantity);db.Orders.Add(order);await db.SaveChangesAsync();return CreatedAtAction(nameof(Get),new {id=order.Id},new OrderResponseDto(order.Id,order.TotalAmount,order.OrderDate));
 }
 [HttpGet("{id:int}")] public async Task<ActionResult<OrderResponseDto>> Get(int id){var o=await db.Orders.FindAsync(id);return o is null?NotFound():Ok(new OrderResponseDto(o.Id,o.TotalAmount,o.OrderDate));}
}
