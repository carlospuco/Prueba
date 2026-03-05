using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models.Entities;
using ProductService.Models.Requests;
using ProductService.Repositories.Interfaces;

namespace ProductService.Repositories.Implementations;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) => _context = context;

    public async Task<(List<Product> Items, int TotalCount)> GetAllAsync(ProductFilterRequest filters)
    {
        var query = _context.Products.AsNoTracking().AsQueryable();

        // ── Filtros dinámicos ────────────────────────────────────────────────
        if (!string.IsNullOrWhiteSpace(filters.Name))
            query = query.Where(p => p.Name.Contains(filters.Name));

        if (!string.IsNullOrWhiteSpace(filters.Category))
            query = query.Where(p => p.Category == filters.Category);

        if (filters.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filters.MinPrice.Value);

        if (filters.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filters.MaxPrice.Value);

        // ── Conteo antes de paginar ──────────────────────────────────────────
        var totalCount = await query.CountAsync();

        // ── Paginación ───────────────────────────────────────────────────────
        var items = await query
            .OrderBy(p => p.Id)
            .Skip((filters.PageNumber - 1) * filters.PageSize)
            .Take(filters.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Product?> GetByIdAsync(int id) =>
        await _context.Products.FindAsync(id);

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Product?> UpdateStockAsync(int id, int delta)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return null;

        var newStock = product.Stock + delta;
        if (newStock < 0)
            throw new InvalidOperationException(
                $"Insufficient stock. Current stock: {product.Stock}, requested delta: {delta}.");

        product.Stock = newStock;
        await _context.SaveChangesAsync();
        return product;
    }
}
