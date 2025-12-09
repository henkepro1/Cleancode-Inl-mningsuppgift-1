namespace Inlämningsuppgift_1.Infrastructure.DTO.Request
{
    public class CreateProductRequest
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
