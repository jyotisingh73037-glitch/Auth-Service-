using InventoryService.DTOs;
using InventoryService.Entities;
using InventoryService.Repositories;

namespace InventoryService.Services;

public class ProductManager : IProductService
{
    private readonly IProductRepository _repository;

    public ProductManager(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product> CreateAsync(ProductDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            StockQty = dto.StockQty
        };

        return await _repository.AddAsync(product);
    }
}