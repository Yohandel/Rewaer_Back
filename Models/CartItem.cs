namespace ReWear.API.Models;

public class CartItem
{
    public int CartDetailId { get; set; }

    public int ArticleId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public decimal Subtotal { get; set; }
}