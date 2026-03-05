namespace ProductService.Models.DTOs;

/// <summary>Versión reducida del producto. Usado en listados paginados.</summary>
public class ProductSummaryDto
{
    public int      Id       { get; set; }
    public string   Name     { get; set; } = string.Empty;
    public string?  Category { get; set; }
    public decimal  Price    { get; set; }
    public int      Stock    { get; set; }
}
