using Kodeqa_Task.DomainModels.Models;
using Kodeqa_Task.DTOs;

namespace Kodeqa_Task.Mappers
{
    public static class ProductMappers
    {
        public static ProductDTO ToProductDTO(this Product product)
        {
            return new ProductDTO()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Quantity = product.Quantity
            };
        }


        public static Product ToProduct(this CreateProductDTO createProductDTO)
        {
            return new Product()
            {
                Name = createProductDTO.Name,
                Description = createProductDTO.Description,
                Quantity = createProductDTO.Quantity
            };
        }

        public static void UpdateProduct(this UpdateProductDTO dto, Product product)
        {
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Quantity = dto.Quantity;
        }
    }
}
