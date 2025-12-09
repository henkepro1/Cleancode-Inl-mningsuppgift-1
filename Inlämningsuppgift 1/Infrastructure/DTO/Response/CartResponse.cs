namespace Inlämningsuppgift_1.Infrastructure.DTO.Response
{
    public class CartResponse
    {
        public List<CartItemResponse> Items { get; set; } = new();
    }
}
