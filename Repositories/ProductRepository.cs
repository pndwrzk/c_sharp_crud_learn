using Microsoft.EntityFrameworkCore;
using MyApp.Api.Data;
using MyApp.Api.Models;

namespace MyApp.Api.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Product product, CancellationToken ct = default)
        {
            await _db.Products.AddAsync(product, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var p = await _db.Products.FindAsync(new object[]{id}, ct);
            if (p == null) return;
            _db.Products.Remove(p);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
            await _db.Products.AnyAsync(x => x.Id == id, ct);

        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default) =>
            await _db.Products.AsNoTracking().ToListAsync(ct);

        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task UpdateAsync(Product product, CancellationToken ct = default)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync(ct);
        }
    }
}
