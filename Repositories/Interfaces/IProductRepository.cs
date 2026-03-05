using ProductService.Models.Entities;
using ProductService.Models.Requests;

namespace ProductService.Repositories.Interfaces;

public interface IProductRepository
{
    /// <summary>Retorna la página de productos y el conteo total sin paginar.</summary>
    Task<(List<Product> Items, int TotalCount)> GetAllAsync(ProductFilterRequest filters);

    Task<Product?> GetByIdAsync(int id);

    Task<Product> CreateAsync(Product product);

    Task<Product> UpdateAsync(Product product);

    /// <returns>True si se eliminó, false si no existía.</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Aplica un delta al stock del producto de forma atómica.
    /// Lanza InvalidOperationException si el stock resultante quedaría negativo.
    /// Retorna null si el producto no existe.
    /// </summary>
    Task<Product?> UpdateStockAsync(int id, int delta);
}
