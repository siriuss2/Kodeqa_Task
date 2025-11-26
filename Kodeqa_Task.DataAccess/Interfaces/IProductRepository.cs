namespace Kodeqa_Task.DataAccess.Interfaces
{
    using Kodeqa_Task.DomainModels.Models;
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task CreateAsync(Product entity);
        Task UpdateAsync(Product entity);
        Task DeleteAsync(Guid id);
    }
}
