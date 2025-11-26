namespace Kodeqa_Task.Services.Implementations
{
    using Kodeqa_Task.DataAccess.Interfaces;
    using Kodeqa_Task.DTOs;
    using Kodeqa_Task.Mappers;
    using Kodeqa_Task.Services.Interfaces;
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductDTO>> GetAllAsync()
        {
            var productsDb = await _productRepository.GetAllAsync();

            if (productsDb == null)
                throw new Exception("No products found. Contact support.");

            return productsDb.Select(p => p.ToProductDTO()).ToList();
        }

        public async Task<ProductDTO?> GetByIdAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return null;

            return product.ToProductDTO();
        }

        public async Task<ProductDTO> CreateAsync(CreateProductDTO dto)
        {
            var product = dto.ToProduct();

            await _productRepository.CreateAsync(product);
            return product.ToProductDTO();
        }

        public async Task<ProductDTO> UpdateAsync(Guid id, UpdateProductDTO dto)
        {
            var existing = await _productRepository.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Product not found.");

            dto.UpdateProduct(existing);

            await _productRepository.UpdateAsync(existing);

            return existing.ToProductDTO();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _productRepository.GetByIdAsync(id);
            if (existing == null)
                return false;

            await _productRepository.DeleteAsync(id);
            return true;
        }
    }
}
