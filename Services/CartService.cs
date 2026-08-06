using System.Security.Claims;
using ReWear.API.DTOs;
using ReWear.API.Models;

public class CartService
{
    private readonly CartRepository _repository;

    public CartService(CartRepository cartRepository)
    {
        _repository = cartRepository;
    }


    public async Task<List<CartItem>> GetCart(int cartId)
    {
        return await _repository.GetCartItems(cartId);
    }

    public async Task<AddCartItemDto> AddItem(AddCartItemDto dto)
    {
        if (dto.Quantity <= 0)
        {
            throw new Exception(
                "La cantidad debe ser mayor que cero");
        }

        var stock =
      await _repository.GetStock(
          dto.ArticleId);

        var currentQuantity =
            await _repository.GetCurrentQuantityInCart(
                dto.CartId,
                dto.ArticleId);

        var finalQuantity =
            currentQuantity + dto.Quantity;

        if (stock <= 0)
        {
            throw new Exception(
                "El artículo no está disponible");
        }
        else if (finalQuantity > stock)
        {
            throw new Exception(
               $"Solo hay {stock} unidades disponibles");
        }

        return await _repository.AddItem(dto);
    }

    public async Task UpdateQuantity(UpdateCartItemDto dto)
    {
        if (dto.Quantity <= 0)
        {
            throw new Exception(
                "La cantidad debe ser mayor que cero");
        }

        await _repository.UpdateQuantity(dto);
    }

    public async Task RemoveItem(int cartDetailId)
    {
        await _repository.RemoveItem(cartDetailId);
    }

    public async Task Checkout(int cartId, int clientId)
    {
        var items =
            await _repository.GetCartItems(cartId);

        if (!items.Any())
        {
            throw new Exception(
                "El carrito está vacío");
        }

        decimal total =
            items.Sum(x => x.Subtotal);

        var orderId =
            await _repository.CreateOrder(
                clientId,
                total);

        foreach (var item in items)
        {
            await _repository.CreateOrderDetail(
                orderId,
                item.ArticleId,
                item.Quantity,
                item.Price);

            await _repository.ReduceInventory(
                item.ArticleId,
                item.Quantity);
        }
    }


    public async Task<CartDto?> GetCartByClient(
    int clientId)
{
    return await _repository
        .GetCartByClient(clientId);
}
}