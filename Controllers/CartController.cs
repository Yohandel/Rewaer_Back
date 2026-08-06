using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReWear.API.DTOs;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{

    private readonly CartService _service;

    public CartController(CartService service)
    {
        _service = service;
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
    AddCartItemDto dto)
    {
        await _service.AddItem(dto);

        return Ok(new
        {
            Message = "Producto agregado"
        });
    }

    [HttpGet("{cartId}")]
    public async Task<IActionResult> GetCart(
    int cartId)
    {
        var result =
            await _service.GetCart(cartId);

        return Ok(result);
    }

    [HttpPut("items")]
    public async Task<IActionResult> UpdateQuantity(
    UpdateCartItemDto dto)
    {
        await _service.UpdateQuantity(dto);

        return Ok();
    }

    [HttpDelete("items/{cartDetailId}")]
    public async Task<IActionResult> RemoveItem(
    int cartDetailId)
    {
        await _service.RemoveItem(cartDetailId);

        return Ok();
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
    CheckoutDto dto)
    {
        var clientId =
            int.Parse(
                User.FindFirst(
                    ClaimTypes.NameIdentifier)!
                    .Value);

        await _service.Checkout(
            dto.CartId,
            clientId);

        return Ok(new
        {
            Message =
                "Pedido creado correctamente"
        });
    }

    [HttpGet("client/{clientId}")]
    public async Task<IActionResult> GetCartByClient(
    int clientId)
    {
        var cart =
            await _service
                .GetCartByClient(clientId);

        if (cart is null)
        {
            return NotFound();
        }

        return Ok(cart);
    }
}