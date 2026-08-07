using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly CartRepository _repository;

    public InventoryController(
        IConfiguration configuration, CartRepository cartRepository)
    {
        _configuration = configuration;
        _repository = cartRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetInventory()
    {
        var inventory = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ListarInventario",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            inventory.Add(new
            {
                Id = reader["id_inventario"],
                Cantidad = reader["cantidad"],
                Ubicacion = reader["ubicacion_almacen"],
                ArticuloId = reader["id_articulo"],
                Articulo = reader["articulo_nombre"]
            });
        }

        return Ok(inventory);
    }

    [HttpPost]
    public async Task<ActionResult> CreateInventory([FromBody] Inventory inventory)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString("DefaultConnection")
            );

            using SqlCommand command = new(
                "sp_InsertarInventario",
                connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Id_articulo", inventory.id_articulo);
            command.Parameters.AddWithValue("@Cantidad", inventory.cantidad);
            command.Parameters.AddWithValue("@Ubicacion_almacen", inventory.ubicacion_almacen);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            return Ok();
        }
        catch (SqlException ex)
        {

            return BadRequest(new
            {
                message = ex.Message
            });
        }

    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateInventory(int id, [FromBody] Inventory inventory)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString("DefaultConnection")
            );

            using SqlCommand command = new(
                "sp_ActualizarInventario",
                connection
            );
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Id_inventario", id);
            command.Parameters.AddWithValue("@Cantidad", inventory.cantidad);
            command.Parameters.AddWithValue("@Ubicacion_almacen", inventory.ubicacion_almacen);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            return Ok();
        }
        catch (SqlException ex)
        {

            return BadRequest(new
            {
                message = ex.Message

            });
        }
    }

    [HttpPost("reduce")]
    public async Task<IActionResult> ReduceInventory([FromBody] Inventory request)
    {
        // Validar que la cantidad recibida sea válida
        if (request.cantidad <= 0)
        {
            return BadRequest(new { message = "La cantidad a descontar debe ser mayor a cero." });
        }

        if (request.id_articulo <= 0)
        {
            return BadRequest(new
            {
                message = "Artículo inválido."
            });
        }

        try
        {
            // Llamada al método de tu repositorio
            await _repository.ReduceInventory(request.id_articulo, request.cantidad);

            return Ok(new { message = "Stock reducido correctamente." });
        }
        catch (SqlException ex)
        {
            // Atrapa excepciones lanzadas por el Stored Procedure (ej. RAISERROR si no hay stock suficiente)
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Ocurrió un error inesperado al reducir el inventario.",
                details = ex.Message
            });
        }
    }
}