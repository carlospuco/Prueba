namespace ProductService.Models.Requests;

/// <summary>
/// Usado por PATCH /api/products/{id}/stock.
/// Delta positivo = incremento (Purchase), negativo = decremento (Sale).
/// </summary>
public class UpdateStockRequest
{
    public int Delta { get; set; }
}
