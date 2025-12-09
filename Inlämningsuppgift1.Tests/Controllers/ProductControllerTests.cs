using Inlämningsuppgift_1.Controllers;
using Inlämningsuppgift_1.Domain.Entities;
using Inlämningsuppgift_1.Infrastructure.DTO.Request;
using Inlämningsuppgift_1.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Inlämningsuppgift1.Tests.Controllers
{
    public class ProductControllerTests
    {
        [Fact]
        public void Get_ShouldReturnNotFound_WhenProductMissing()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.GetById(10)).Returns((Product) null);

            var controller = new ProductController(mock.Object);

            Assert.IsType<NotFoundResult>(controller.Get(10));
        }

        [Fact]
        public void Get_ShouldReturnOk_WhenFound()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.GetById(1)).Returns(new Product { Id = 1, Name = "Pen" });

            var controller = new ProductController(mock.Object);

            var result = Assert.IsType<OkObjectResult>(controller.Get(1));
            Assert.IsType<Product>(result.Value);
        }

        [Fact]
        public void Create_ShouldReturnBadRequest_WhenMissingName()
        {
            var controller = new ProductController(new Mock<IProductService>().Object);
            var req = new CreateProductRequest { Name = "", Price = 10, Stock = 5 };

            Assert.IsType<BadRequestObjectResult>(controller.Create(req));
        }

        [Fact]
        public void Create_ShouldReturnCreated_WhenValid()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.Create("Pen", 10, 5))
                .Returns(new Product { Id = 1, Name = "Pen" });

            var controller = new ProductController(mock.Object);
            var req = new CreateProductRequest { Name = "Pen", Price = 10, Stock = 5 };

            Assert.IsType<CreatedAtActionResult>(controller.Create(req));
        }

        [Fact]
        public void IncreaseStock_ShouldReturnBadRequest_WhenAmountInvalid()
        {
            var controller = new ProductController(new Mock<IProductService>().Object);

            Assert.IsType<BadRequestObjectResult>(controller.IncreaseStock(1, 0));
        }

        [Fact]
        public void IncreaseStock_ShouldReturnNotFound_WhenServiceReturnsFalse()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.ChangeStock(5, 10)).Returns(false);

            var controller = new ProductController(mock.Object);

            Assert.IsType<NotFoundResult>(controller.IncreaseStock(5, 10));
        }
    }
}
