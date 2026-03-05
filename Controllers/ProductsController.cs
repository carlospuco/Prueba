using Microsoft.AspNetCore.Mvc;
using ProductService.Models.Requests;
using ProductService.Services.Interfaces;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService) =>
        _productService = productService;

    // ── GET /api/products ────────────────────────────────────────────────────
    /// <summary>Lista productos con paginación y filtros dinámicos.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilterRequest filters)
    {
        var result = await _productService.GetAllAsync(filters);
        return StatusCode(result.StatusCode, result);
    }

    // ── GET /api/products/{id} ───────────────────────────────────────────────
    /// <summary>Obtiene un producto por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    // ── POST /api/products ───────────────────────────────────────────────────
    /// <summary>Crea un nuevo producto.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        var result = await _productService.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    // ── PUT /api/products/{id} ───────────────────────────────────────────────
    /// <summary>Actualiza un producto completo por ID.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        var result = await _productService.UpdateAsync(id, request);
        return StatusCode(result.StatusCode, result);
    }

    // ── DELETE /api/products/{id} ────────────────────────────────────────────
    /// <summary>Elimina un producto por ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    // ── PATCH /api/products/{id}/stock ───────────────────────────────────────
    /// <summary>
    /// Actualiza el stock con un delta. Uso interno desde TransactionService.
    /// Delta positivo = incremento (Purchase), negativo = decremento (Sale).
    /// </summary>
    [HttpPatch("{id:int}/stock")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var result = await _productService.UpdateStockAsync(id, request);
        return StatusCode(result.StatusCode, result);
    }
}
