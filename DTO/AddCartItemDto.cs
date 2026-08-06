namespace ReWear.API.DTOs;

public class AddCartItemDto
{
    public int CartId { get; set; }

    public int ArticleId { get; set; }

    public int Quantity { get; set; }
}