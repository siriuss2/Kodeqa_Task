using Kodeqa_Task.DataAccess.DataContext;
using Kodeqa_Task.DataAccess.Interfaces;
using Kodeqa_Task.DomainModels.Models;
using Microsoft.EntityFrameworkCore;

namespace Kodeqa_Task.DataAccess.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly KodeqaTaskDbContext _dbContext;

        public ProductRepository(KodeqaTaskDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _dbContext.Products.ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Products.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task CreateAsync(Product entity)
        {
            await _dbContext.Products.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product entity)
        {
            _dbContext.Products.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
                return;

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
        }
    }
}
