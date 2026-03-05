namespace ProductService.Models.DTOs;

/// <summary>Respuesta completa del producto. Usado en GET by ID, POST y PUT.</summary>
public class ProductDto
{
    public int      Id          { get; set; }
    public string   Name        { get; set; } = string.Empty;
    public string?  Description { get; set; }
    public string?  Category    { get; set; }
    public string?  ImageUrl    { get; set; }
    public decimal  Price       { get; set; }
    public int      Stock       { get; set; }
}
