using InventoryService.DTOs;
using InventoryService.Entities;

namespace InventoryService.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();

        Task<Product> CreateAsync(ProductDto dto);
    }
}
