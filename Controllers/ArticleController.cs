using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ReWear.API.DTOs;

[ApiController]
[Route("api/[controller]")]

public class ArticleController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ArticleController(IConfiguration configuration, StockService stockService)
    {
        _configuration = configuration;

    }

    [HttpGet("articulos")]
    public async Task<IActionResult> GetArticulos()
    {
        var articulos = new List<ArticleResponse>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ListarArticulosCatalogo", connection);
        command.CommandType = CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            articulos.Add(new ArticleResponse
            {
                Id = Convert.ToInt32(reader["id_articulo"]),
                Name = reader["nombre"].ToString(),
                Description = reader["descripcion"].ToString(),
                Price = Convert.ToDecimal(reader["precio"]),
                PhysicalState = reader["estado_fisico"].ToString(),
                CategoryId = Convert.ToInt32(reader["id_categoria"]),
                CategoryName = reader["nombre_categoria"].ToString(),
                Stock = Convert.ToInt32(reader["stock"]),
                Owner = reader["propietario"].ToString(),
                OwnerId = Convert.ToInt32(reader["id_propietario"])
            });
        }

        return Ok(articulos);
    }

    [HttpGet("articulos/{id}")]
    public async Task<IActionResult> GetArticulo(int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ConsultarArticuloCatalogo", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@Id_articulo", id);

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var articulo = new ArticleResponse
            {
                Id = Convert.ToInt32(reader["id_articulo"]),
                Name = reader["nombre"].ToString(),
                Description = reader["descripcion"].ToString(),
                Price = Convert.ToDecimal(reader["precio"]),
                PhysicalState = reader["estado_fisico"].ToString(),
                CategoryId = Convert.ToInt32(reader["id_categoria"]),
                CategoryName = reader["nombre_categoria"].ToString(),
                Stock = Convert.ToInt32(reader["stock"]),
                Owner = reader["propietario"].ToString(),
                OwnerId = Convert.ToInt32(reader["id_propietario"])
            };

            return Ok(articulo);
        }

        return NotFound(new { Message = "Artículo no encontrado." });
    }
    [Authorize]
    [HttpPost("articulos")]
    public async Task<IActionResult> CreateArticulo([FromBody] ArticleDto articulo)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_InsertarArticulo", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.AddWithValue("@Nombre", articulo.Name);
        command.Parameters.AddWithValue("@Descripcion", articulo.Description);
        command.Parameters.AddWithValue("@Precio", articulo.Price);
        command.Parameters.AddWithValue("@Estado_fisico", articulo.PhysicalState);
        command.Parameters.AddWithValue("@Id_categoria", articulo.CategoryId);
        command.Parameters.AddWithValue("@Id_propietario", articulo.OwnerId);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return Ok(new { Message = "Artículo creado exitosamente." });
    }
    [Authorize]
    [HttpPut("articulos/{id}")]
    public async Task<IActionResult> UpdateArticulo(int id, [FromBody] ArticleDto articulo)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ActualizarArticulo", connection);
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.AddWithValue("@Id_articulo", id);
        command.Parameters.AddWithValue("@Nombre", articulo.Name);
        command.Parameters.AddWithValue("@Descripcion", articulo.Description);
        command.Parameters.AddWithValue("@Precio", articulo.Price);
        command.Parameters.AddWithValue("@Estado_fisico", articulo.PhysicalState);
        command.Parameters.AddWithValue("@Id_categoria", articulo.CategoryId);
        command.Parameters.AddWithValue("@Id_propietario", articulo.OwnerId);

        await connection.OpenAsync();
        int rowsAffected = await command.ExecuteNonQueryAsync();

        if (rowsAffected == 0)
        {
            return NotFound(new { Message = "Artículo no encontrado." });
        }

        return Ok(new { Message = "Artículo actualizado exitosamente." });
    }
}