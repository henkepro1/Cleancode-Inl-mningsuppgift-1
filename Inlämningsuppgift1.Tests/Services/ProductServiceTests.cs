using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inlämningsuppgift1.Tests.Services
{
    public class ProductServiceTests
    {
        [Fact]
        public void GetAll_ShouldReturnAllProducts()
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(r => r.GetAll()).Returns(new[]
            {
            new Product { Id = 1 },
            new Product { Id = 2 }
        });

            var productService = new ProductService(repo.Object);

            var products = productService.GetAll();

            Assert.Equal(2, products.Count());
        }

        [Fact]
        public void GetById_ShouldReturnProduct_WhenFound()
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(r => r.GetById(1)).Returns(new Product { Id = 1 });

            var productService = new ProductService(repo.Object);

            var result = productService.GetById(1);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetById_ShouldReturnNull_WhenNotFound()
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(r => r.GetById(1)).Returns((Product) null);

            var productService = new ProductService(repo.Object);

            var result = productService.GetById(1);

            Assert.Null(result);
        }

        [Fact]
        public void Search_ShouldReturnFilteredProducts()
        {
            var repo = new Mock<IProductRepository>();

            repo.Setup(r => r.GetAll()).Returns(new[]
            {
            new Product { Name = "Pen" },
            new Product { Name = "Mug" },
            new Product { Name = "Pencil" }
        });

            var productService = new ProductService(repo.Object);

            var result = productService.Search("pen");

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public void Create_ShouldAddProduct()
        {
            var repo = new Mock<IProductRepository>();
            var productService = new ProductService(repo.Object);

            var product = productService.Create("Pistol", 10, 5);

            repo.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
            Assert.Equal("Pistol", product.Name);
        }

        [Fact]
        public void ChangeStock_ShouldReturnFalse_WhenNotFound()
        {
            var repo = new Mock<IProductRepository>();
            repo.Setup(r => r.GetById(5)).Returns((Product) null);

            var productService = new ProductService(repo.Object);

            var result = productService.ChangeStock(5, 10);

            Assert.False(result);
        }

        [Fact]
        public void ChangeStock_ShouldUpdateStock_WhenFound()
        {
            var repo = new Mock<IProductRepository>();

            var product = new Product { Id = 3, Stock = 10 };

            repo.Setup(r => r.GetById(3)).Returns(product);

            var productService = new ProductService(repo.Object);

            var ok = productService.ChangeStock(3, 5);

            Assert.True(ok);
            Assert.Equal(15, product.Stock);
            repo.Verify(r => r.Update(product), Times.Once);
        }
    }
}
