using System.Data;
using Microsoft.Data.SqlClient;
using ReWear.API.Data;
using ReWear.API.DTOs;
using ReWear.API.Models;

public class CartRepository
{
    private readonly SqlConnectionFactory _factory;

    public CartRepository(SqlConnectionFactory factory)
    {
        _factory = factory;
    }
    public async Task<AddCartItemDto> AddItem(AddCartItemDto dto)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_AgregarArticuloCarrito",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@id_carrito",
            dto.CartId);

        command.Parameters.AddWithValue(
            "@Id_articulo",
            dto.ArticleId);

        command.Parameters.AddWithValue(
            "@Cantidad",
            dto.Quantity);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return dto;
    }

    public async Task<UpdateCartItemDto> UpdateQuantity(
        UpdateCartItemDto dto)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_ActualizarCantidadCarrito",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@id_carrito_detalle",
            dto.CartDetailId);

        command.Parameters.AddWithValue(
            "@cantidad",
            dto.Quantity);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return dto;
    }

    public async Task RemoveItem(
        int cartDetailId)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_EliminarArticuloCarrito",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@id_carrito_detalle",
            cartDetailId);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }

    public async Task<int> CreateOrder(
        int clientId,
        decimal total)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_CrearPedido",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_cliente",
            clientId);

        command.Parameters.AddWithValue(
            "@Total",
            total);

        await connection.OpenAsync();

        var result =
            await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<List<CartItem>> GetCartItems(
    int cartId)
    {
        var items = new List<CartItem>();

        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_ListarDetalleCarrito",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_carrito",
            cartId);

        await connection.OpenAsync();

        using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(new CartItem
            {
                CartDetailId =
                    Convert.ToInt32(
                        reader["id_carrito_detalle"]),

                ArticleId =
                    Convert.ToInt32(
                        reader["id_articulo"]),

                Name =
                    reader["nombre"].ToString()!,

                Price =
                    Convert.ToDecimal(
                        reader["precio"]),

                Quantity =
                    Convert.ToInt32(
                        reader["cantidad"]),

                Subtotal =
                    Convert.ToDecimal(
                        reader["Subtotal"])
            });
        }

        return items;
    }

    public async Task CreateOrderDetail(
    int orderId,
    int articleId,
    int quantity,
    decimal price)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_InsertarDetallePedido",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_pedido",
            orderId);

        command.Parameters.AddWithValue(
            "@Id_articulo",
            articleId);

        command.Parameters.AddWithValue(
            "@Cantidad",
            quantity);

        command.Parameters.AddWithValue(
            "@Precio",
            price);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }

    public async Task ReduceInventory(
    int articleId,
    int quantity)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_ReducirStockInventario",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_articulo",
            articleId);

        command.Parameters.AddWithValue(
            "@CantidadADescontar",
            quantity);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }

    public async Task<int> GetStock(int articleId)
    {
        using var connection = _factory.CreateConnection();

        using var command = new SqlCommand(
            "sp_ConsultarStockArticulo",
            connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_articulo",
            articleId);

        await connection.OpenAsync();

        var result = await command.ExecuteScalarAsync();

        return result == null ? 0 : Convert.ToInt32(result);
    }

    public async Task<int> GetCurrentQuantityInCart(
        int cartId,
        int articleId)
    {
        using var connection =
            _factory.CreateConnection();

        var query = @"
        SELECT ISNULL(cantidad,0)
        FROM Carrito_Detalle
        WHERE id_carrito = @cartId
        AND id_articulo = @articleId";

        using var command =
            new SqlCommand(query, connection);

        command.Parameters.AddWithValue(
            "@cartId",
            cartId);

        command.Parameters.AddWithValue(
            "@articleId",
            articleId);

        await connection.OpenAsync();

        var result =
            await command.ExecuteScalarAsync();

        return result == null
            ? 0
            : Convert.ToInt32(result);
    }

    public async Task<CartDto?> GetCartByClient(
    int clientId)
    {
        using var connection =
            _factory.CreateConnection();

        using var command =
            new SqlCommand(
                "sp_ObtenerCarritoCliente",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_cliente",
            clientId);

        await connection.OpenAsync();

        using var reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new CartDto
            {
                CartId =
                    Convert.ToInt32(
                        reader["id_carrito"]),

                ClientId =
                    Convert.ToInt32(
                        reader["id_cliente"]),

                CreatedAt =
                    Convert.ToDateTime(
                        reader["fecha_creacion"])
            };
        }

        return null;
    }

    public async Task EmptyCart(
        int cartId,
        SqlConnection connection,
        SqlTransaction transaction)
    {
        using var command = new SqlCommand(
            "sp_VaciarCarrito",
            connection,
            transaction);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_carrito",
            cartId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Checkout(
    int cartId,
    int clientId)
    {
        using var connection =
            _factory.CreateConnection();

        await connection.OpenAsync();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            var items = await GetCartItems(cartId);

            if (!items.Any())
            {
                throw new Exception(
                    "El carrito está vacío");
            }

            decimal total =
                items.Sum(x => x.Subtotal);

            var orderId =
                await CreateOrder(
                    clientId,
                    total);

            foreach (var item in items)
            {
                await CreateOrderDetail(orderId, item.ArticleId, item.Quantity, item.Price);

                await ReduceInventory(item.ArticleId, item.Quantity);
            }

            await EmptyCart(
                cartId,
                connection,
                transaction);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

}



