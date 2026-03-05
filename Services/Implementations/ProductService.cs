using ProductService.Models.Common;
using ProductService.Models.DTOs;
using ProductService.Models.Entities;
using ProductService.Models.Requests;
using ProductService.Repositories.Interfaces;
using ProductService.Services.Interfaces;

namespace ProductService.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository) => _repository = repository;

    // ── GET all (paginado + filtros) ─────────────────────────────────────────
    public async Task<PagedResponse<List<ProductSummaryDto>>> GetAllAsync(ProductFilterRequest filters)
    {
        var (items, totalCount) = await _repository.GetAllAsync(filters);
        var dtos = items.Select(MapToSummaryDto).ToList();

        return PagedResponse<List<ProductSummaryDto>>.Ok(
            dtos,
            totalCount,
            filters.PageNumber,
            filters.PageSize);
    }

    // ── GET by ID ────────────────────────────────────────────────────────────
    public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        return product is null
            ? ApiResponse<ProductDto>.NotFound($"Product with ID {id} not found.")
            : ApiResponse<ProductDto>.Ok(MapToDto(product));
    }

    // ── POST (create) ────────────────────────────────────────────────────────
    public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Name        = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Category    = request.Category?.Trim(),
            ImageUrl    = request.ImageUrl?.Trim(),
            Price       = request.Price,
            Stock       = request.Stock
        };

        var created = await _repository.CreateAsync(product);
        return ApiResponse<ProductDto>.Created(MapToDto(created), "Product created successfully.");
    }

    // ── PUT (update completo) ────────────────────────────────────────────────
    public async Task<ApiResponse<ProductDto>> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null)
            return ApiResponse<ProductDto>.NotFound($"Product with ID {id} not found.");

        product.Name        = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Category    = request.Category?.Trim();
        product.ImageUrl    = request.ImageUrl?.Trim();
        product.Price       = request.Price;
        product.Stock       = request.Stock;

        var updated = await _repository.UpdateAsync(product);
        return ApiResponse<ProductDto>.Ok(MapToDto(updated), "Product updated successfully.");
    }

    // ── DELETE ───────────────────────────────────────────────────────────────
    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        return deleted
            ? ApiResponse<bool>.Ok(true, "Product deleted successfully.")
            : ApiResponse<bool>.NotFound($"Product with ID {id} not found.");
    }

    // ── PATCH /stock (llamado interno desde TransactionService) ──────────────
    public async Task<ApiResponse<ProductDto>> UpdateStockAsync(int id, UpdateStockRequest request)
    {
        try
        {
            var product = await _repository.UpdateStockAsync(id, request.Delta);

            return product is null
                ? ApiResponse<ProductDto>.NotFound($"Product with ID {id} not found.")
                : ApiResponse<ProductDto>.Ok(MapToDto(product), "Stock updated successfully.");
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse<ProductDto>.BadRequest(ex.Message);
        }
    }

    // ── Mappers privados ─────────────────────────────────────────────────────
    private static ProductDto MapToDto(Product p) => new()
    {
        Id          = p.Id,
        Name        = p.Name,
        Description = p.Description,
        Category    = p.Category,
        ImageUrl    = p.ImageUrl,
        Price       = p.Price,
        Stock       = p.Stock
    };

    private static ProductSummaryDto MapToSummaryDto(Product p) => new()
    {
        Id       = p.Id,
        Name     = p.Name,
        Category = p.Category,
        Price    = p.Price,
        Stock    = p.Stock
    };
}
