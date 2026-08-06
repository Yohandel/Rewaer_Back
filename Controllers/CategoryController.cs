using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ReWear.API.DTOs;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoryController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public CategoryController(IConfiguration configuration)
    {
        _configuration = configuration;

    }

    [HttpGet("categorias")]
    public async Task<IActionResult> GetCategorias()
    {
        var categorias = new List<CategoryResponse>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ListarCategorias", connection);
        command.CommandType = CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            categorias.Add(new CategoryResponse
            {
                Id = Convert.ToInt32(reader["id_categoria"]),
                Name = reader["nombre"].ToString(),
                Description = reader["descripcion"].ToString(),
                Estado = Convert.ToBoolean(reader["estado"])
            });
        }

        return Ok(categorias);
    }

    [HttpGet("categorias/{id}")]
    public async Task<IActionResult> GetCategoria(int id)
    {
        CategoryResponse? categoria = null;

        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ConsultarCategoria", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@Id_categoria", id);

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            categoria = new CategoryResponse
            {
                Name = reader["nombre"].ToString(),
                Description = reader["descripcion"].ToString(),
                Estado = Convert.ToBoolean(reader["estado"])
            };
        }

        if (categoria == null)
        {
            return NotFound();
        }

        return Ok(categoria);
    }

    [HttpPost("categorias")]
    public async Task<IActionResult> CreateCategoria([FromBody] CategoryDto categoria)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_InsertarCategoria", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@Nombre", categoria.Name);
        command.Parameters.AddWithValue("@Descripcion", categoria.Description);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return Ok(categoria);
    }

    [HttpPut("categorias/{id}")]
    public async Task<IActionResult> UpdateCategoria(int id, [FromBody] CategoryDto categoria)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ActualizarCategoria", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@Id_categoria", id);
        command.Parameters.AddWithValue("@Nombre", categoria.Name);
        command.Parameters.AddWithValue("@Descripcion", categoria.Description);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return Ok(categoria);
    }

    [HttpDelete("categorias/{id}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString("DefaultConnection"));

            using SqlCommand command = new("sp_EliminarCategoria", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Id_categoria", id);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return Ok(new { Message = $"Categoría con ID {id} eliminada correctamente." });
        }
        catch (SqlException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}