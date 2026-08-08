using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/[controller]")]
public class RoleController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public RoleController(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetRoles()
    {
        var roles = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ListarRoles",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            roles.Add(new
            {
                Id = reader["id_rol"],
                Nombre = reader["nombre_rol"],
                Descripcion = reader["descripcion"],
                Estado = reader["estado"]
            });
        }

        return Ok(roles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRole(
    int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ConsultarRol",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_rol",
            id);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return NotFound();

        return Ok(new
        {
            Id = reader["id_rol"],
            Nombre = reader["nombre_rol"],
            Descripcion = reader["descripcion"]
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRole(
    [FromBody] Role role)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_InsertarRol",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Nombre_rol",
            role.nombre_rol);

        command.Parameters.AddWithValue(
            "@Descripcion",
            role.descripcion);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok();
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRole(
    int id,
    [FromBody] Role role)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ActualizarRol",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_rol",
            id);

        command.Parameters.AddWithValue(
            "@Nombre_rol",
            role.nombre_rol);

        command.Parameters.AddWithValue(
            "@Descripcion",
            role.descripcion);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_CambiarEstadoRol",
                connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Id_rol",
                id);

            command.Parameters.AddWithValue(
                "@Estado",
                "Inactivo");

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return NoContent();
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