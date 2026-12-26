using System.ComponentModel.DataAnnotations;
namespace MiniStore.Api.DTOs.Products;
public class CreateProductDto { [Required] public string Name {get;set;} = ""; [Required] public string Description {get;set;} = ""; [Range(typeof(decimal), "0.01", "9999999999999999")] public decimal Price {get;set;} public string ImageUrl {get;set;} = ""; }
public class UpdateProductDto : CreateProductDto { }
public record ProductResponseDto(int Id,string Name,string Description,decimal Price,string ImageUrl);
