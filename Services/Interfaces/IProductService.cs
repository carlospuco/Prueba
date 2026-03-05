using ProductService.Models.Common;
using ProductService.Models.DTOs;
using ProductService.Models.Requests;

namespace ProductService.Services.Interfaces;

public interface IProductService
{
    Task<PagedResponse<List<ProductSummaryDto>>> GetAllAsync(ProductFilterRequest filters);

    Task<ApiResponse<ProductDto>> GetByIdAsync(int id);

    Task<ApiResponse<ProductDto>> CreateAsync(CreateProductRequest request);

    Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductRequest request);

    Task<ApiResponse<bool>> DeleteAsync(int id);

    /// <summary>
    /// Actualiza el stock aplicando el delta del request.
    /// Llamado internamente desde TransactionService via PATCH /api/products/{id}/stock.
    /// </summary>
    Task<ApiResponse<ProductDto>> UpdateStockAsync(int id, UpdateStockRequest request);
}
