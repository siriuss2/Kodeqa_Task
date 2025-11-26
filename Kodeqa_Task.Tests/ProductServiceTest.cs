namespace Kodeqa_Task.Tests
{
    using FluentAssertions;
    using Kodeqa_Task.DataAccess.Interfaces;
    using Kodeqa_Task.DomainModels.Models;
    using Kodeqa_Task.DTOs;
    using Kodeqa_Task.Services.Implementations;
    using Moq;

    public class ProductServiceTest
    {
        private readonly Mock<IProductRepository> _repoMock;
        private readonly ProductService _service;

        public ProductServiceTest()
        {
            _repoMock = new Mock<IProductRepository>();
            _service = new ProductService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnList()
        {
            var productEntities = new List<Product>
            {
                new Product { Id = Guid.NewGuid(), Name = "Test 1", Description = "D1", Quantity = 1 },
                new Product { Id = Guid.NewGuid(), Name = "Test 2", Description = "D2", Quantity = 2 }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(productEntities);

            var result = await _service.GetAllAsync();

            result.Should().HaveCount(2);
            result.Should().Contain(p => p.Name == "Test 1");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct_WhenExists()
        {
            var id = Guid.NewGuid();
            var product = new Product { Id = id, Name = "Mouse", Description = "Desc", Quantity = 1 };

            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(product);

            var result = await _service.GetByIdAsync(id);

            result.Should().NotBeNull();
            result!.Name.Should().Be("Mouse");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            var id = Guid.NewGuid();
            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Product?)null);

            var result = await _service.GetByIdAsync(id);

            result.Should().BeNull();
        }

        [Fact]
        public async Task CreateAsync_ShouldCallRepository()
        {
            var dto = new CreateProductDTO { Name = "Test", Description = "short", Quantity = 3 };

            _repoMock.Setup(r => r.CreateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

            await _service.CreateAsync(dto);

            _repoMock.Verify(r => r.CreateAsync(It.IsAny<Product>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldCallRepository()
        {
            var id = Guid.NewGuid();
            var existingProduct = new Product { Id = id, Name = "Test", Description = "Desc", Quantity = 1 };

            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingProduct);
            _repoMock.Setup(r => r.DeleteAsync(id)).Returns(Task.CompletedTask);

            await _service.DeleteAsync(id);

            _repoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        }
    }
}
