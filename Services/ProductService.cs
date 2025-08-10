using MyApp.Api.DTOs;
using MyApp.Api.Models;
using MyApp.Api.Repositories;

namespace MyApp.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;

        public async Task<Product> CreateAsync(CreateProductDto dto, CancellationToken ct = default)
        {
            var p = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price
            };
            await _repo.AddAsync(p, ct);
            return p;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var exists = await _repo.ExistsAsync(id, ct);
            if (!exists) return false;
            await _repo.DeleteAsync(id, ct);
            return true;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default) =>
            await _repo.GetAllAsync(ct);

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            await _repo.GetByIdAsync(id, ct);

        public async Task<Product?> UpdateAsync(Guid id, UpdateProductDto dto, CancellationToken ct = default)
        {
            var existing = await _repo.GetByIdAsync(id, ct);
            if (existing == null) return null;

            if (!string.IsNullOrEmpty(dto.Name)) existing.Name = dto.Name;
            if (dto.Description != null) existing.Description = dto.Description;
            if (dto.Price.HasValue) existing.Price = dto.Price.Value;

            await _repo.UpdateAsync(existing, ct);
            return existing;
        }
    }
}
