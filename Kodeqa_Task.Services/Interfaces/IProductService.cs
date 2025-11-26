namespace Kodeqa_Task.Services.Interfaces
{
    using Kodeqa_Task.DTOs;
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllAsync();
        Task<ProductDTO?> GetByIdAsync(Guid id);
        Task<ProductDTO> CreateAsync(CreateProductDTO dto);
        Task<ProductDTO> UpdateAsync(Guid id, UpdateProductDTO dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
