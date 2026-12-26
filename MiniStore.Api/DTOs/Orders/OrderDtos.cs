using System.ComponentModel.DataAnnotations;
namespace MiniStore.Api.DTOs.Orders;
public class CreateOrderDto { [Required] public string CustomerName {get;set;} = ""; [Required] public string Phone {get;set;} = ""; [Required] public string Address {get;set;} = ""; [Required,MinLength(1)] public List<OrderLineDto> Items {get;set;} = new(); }
public class OrderLineDto { [Range(1,int.MaxValue)] public int ProductId {get;set;} [Range(1,10000)] public int Quantity {get;set;} }
public record OrderResponseDto(int Id,decimal TotalAmount,DateTime OrderDate);
