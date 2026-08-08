using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public OrderController(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders(
     [FromQuery] string? status)
    {
        var orders = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ListarPedidos",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Estado",
            (object?)status ?? DBNull.Value);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            orders.Add(new
            {
                PedidoId = reader["id_pedido"],
                IdCliente = reader["id_cliente"],
                Fecha = reader["fecha_pedido"],
                Total = reader["total"],
                Cliente = reader["nombre_cliente"],
                Estado = reader["estado"]
            });
        }

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(
        int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ConsultarPedido",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_pedido",
            id);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return NotFound();

        return Ok(new
        {
            PedidoId = reader["id_pedido"],
            Cliente = reader["id_cliente"],
            Fecha = reader["fecha_pedido"],
            Total = reader["total"],
            Estado = reader["estado"]
        });
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetOrderDetails(
    int id)
    {
        var details = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ConsultarDetallePedido",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_pedido",
            id);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            details.Add(new
            {
                Articulo = reader["nombre"],
                Cantidad = reader["cantidad"],
                PrecioUnitario = reader["precio_unitario"],
                Subtotal =
                    Convert.ToDecimal(
                        reader["cantidad"])
                    *
                    Convert.ToDecimal(
                        reader["precio_unitario"])
            });
        }

        return Ok(details);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelOrder(
    int id)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_CancelarPedido",
                connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Id_pedido",
                id);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message =
                    "Pedido cancelado correctamente"
            });
        }
        catch (SqlException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [Authorize]
    [HttpGet("my-orders/{id}")]
    public async Task<IActionResult> MyOrders(int id)
    {
        var orders = new List<Object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ConsultarPedidosCliente",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@Id_cliente", id);

        await connection.OpenAsync();
        using SqlDataReader reader =
             await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            orders.Add(new
            {
                PedidoId = reader["id_pedido"],
                Total = reader["total"],
                Estado = reader["estado"],
                Fecha = reader["fecha_pedido"],
            });
        }

        Console.WriteLine(orders);
        return Ok(orders);
    }

    [HttpPut("{id}/invoice")]
    public async Task<IActionResult> InvoiceOrder(
    int id)
    {
        using SqlConnection connection =
            new(_configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command =
            new("sp_FacturarPedido",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_pedido",
            id);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok(new
        {
            message = "Pedido facturado"
        });
    }

    [HttpPut("{id}/deliver")]
    public async Task<IActionResult> DeliverOrder(
    int id)
    {
        using SqlConnection connection =
            new(_configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command =
            new("sp_EntregarPedido",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_pedido",
            id);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok(new
        {
            message = "Pedido entregado"
        });
    }
}