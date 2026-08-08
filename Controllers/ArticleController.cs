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
                estado = reader["estado"].ToString(),
                OwnerId = Convert.ToInt32(reader["id_propietario"]),
                ImagenUrl = reader["imagen_url"] == DBNull.Value
                 ? null : reader["imagen_url"].ToString(),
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
                OwnerId = Convert.ToInt32(reader["id_propietario"]),
                ImagenUrl = reader["imagen_url"] == DBNull.Value
                 ? null : reader["imagen_url"].ToString()
            };

            return Ok(articulo);
        }

        return NotFound(new { Message = "Artículo no encontrado." });
    }
    [Authorize]
    [HttpPost("articulos")]
    public async Task<IActionResult> CreateArticulo([FromBody] ArticleDto articulo)
    {
        Console.WriteLine($"Creando artículo: {DateTime.Now}");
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

        var newId = Convert.ToInt32(
       await command.ExecuteScalarAsync());

        return Ok(new
        {
            id = newId
        });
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

    [HttpPost("{id}/image")]
    public async Task<IActionResult> UploadImage(
      int id,
      IFormFile image)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest(new
            {
                message = "Image is required."
            });
        }

        var allowedExtensions = new[]
        {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

        var extension =
            Path.GetExtension(image.FileName)
                .ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new
            {
                message = "Only JPG, JPEG, PNG and WEBP are allowed."
            });
        }

        const long maxSize = 5 * 1024 * 1024;

        if (image.Length > maxSize)
        {
            return BadRequest(new
            {
                message = "Maximum size is 5MB."
            });
        }

        var folder =
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "uploads",
                "products");

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        // Buscar imagen anterior
        string? oldImage = null;

        using (var connection = new SqlConnection(
            _configuration.GetConnectionString("DefaultConnection")))
        {
            await connection.OpenAsync();

            var cmd = new SqlCommand(
                "SELECT imagen_url FROM Articulo WHERE id_articulo=@Id",
                connection);

            cmd.Parameters.AddWithValue("@Id", id);

            oldImage =
                await cmd.ExecuteScalarAsync() as string;
        }

        // Eliminar imagen anterior
        if (!string.IsNullOrWhiteSpace(oldImage))
        {
            var oldPath =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    oldImage.TrimStart('/')
                        .Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.File.Exists(oldPath))
            {
                System.IO.File.Delete(oldPath);
            }
        }

        var uniqueName =
            $"{id}_{Guid.NewGuid():N}{extension}";

        var fullPath =
            Path.Combine(folder, uniqueName);

        using (var stream =
            new FileStream(fullPath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        var imageUrl =
            $"/uploads/products/{uniqueName}";

        using (var connection = new SqlConnection(
            _configuration.GetConnectionString("DefaultConnection")))
        {
            await connection.OpenAsync();

            var cmd = new SqlCommand(
                @"UPDATE Articulo
              SET imagen_url=@Url
              WHERE id_articulo=@Id",
                connection);

            cmd.Parameters.AddWithValue("@Url", imageUrl);
            cmd.Parameters.AddWithValue("@Id", id);

            await cmd.ExecuteNonQueryAsync();
        }

        return Ok(new
        {
            imageUrl
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArticle(int id)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString("DefaultConnection"));

            using SqlCommand command = new(
                "sp_DesactivarArticulo",
                connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Id_articulo", id);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message = "Artículo eliminado correctamente."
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
}