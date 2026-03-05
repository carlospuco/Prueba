namespace ProductService.Models.Requests;

public class ProductFilterRequest
{
    /// <summary>Filtro contains sobre Name (case insensitive).</summary>
    public string?  Name      { get; set; }

    /// <summary>Filtro exact match sobre Category.</summary>
    public string?  Category  { get; set; }

    public decimal? MinPrice  { get; set; }
    public decimal? MaxPrice  { get; set; }

    public int PageNumber { get; set; } = 1;

    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 50 ? 50 : value < 1 ? 1 : value;
    }
}
