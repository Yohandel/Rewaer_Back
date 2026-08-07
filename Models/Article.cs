public class ArticleResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string PhysicalState { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public int Stock { get; set; }

    public string Owner { get; set; } = string.Empty;
    public int OwnerId { get; set; }

    public string? ImagenUrl { get; set; }
    public string? estado { get; set; }

    
}