using MyApp.Api.DTOs;
using MyApp.Api.Models;

namespace MyApp.Api.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default);
        Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Product> CreateAsync(CreateProductDto dto, CancellationToken ct = default);
        Task<Product?> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
