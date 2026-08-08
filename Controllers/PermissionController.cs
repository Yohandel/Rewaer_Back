using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Route("api/[controller]")]
public class PermissionController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public PermissionController(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetPermissions()
    {
        var permissions = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ListarPermisos",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            permissions.Add(new
            {
                Id = reader["id_permiso"],
                Nombre = reader["nombre_permiso"],
                Descripcion = reader["descripcion"],
                Estado = reader["estado"]
            });
        }

        return Ok(permissions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPermission(
        int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ConsultarPermiso",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_permiso",
            id);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return NotFound();

        return Ok(new
        {
            Id = reader["id_permiso"],
            Nombre = reader["nombre_permiso"],
            Descripcion = reader["descripcion"],
            Estado = reader["estado"]
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreatePermission(
     [FromBody] Permission permission)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_InsertarPermiso",
                connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Nombre_permiso", permission.nombre_permiso);

            command.Parameters.AddWithValue("@Descripcion", permission.descripcion);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message =
                    "Permiso creado correctamente."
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

    [HttpPost("assign")]
    public async Task<IActionResult> AssignPermission(
        [FromBody] EmployeePermission request)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_AsignarPermisoEmpleado",
                connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Id_empleado",
                request.id_empleado);

            command.Parameters.AddWithValue(
                "@Id_permiso",
                request.id_permiso);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok("Permiso asignado correctamente");
        }
        catch (SqlException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpDelete("remove")]
    public async Task<IActionResult> RemovePermission(
    [FromBody] EmployeePermission request)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_EliminarPermisoEmpleado",
                connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Id_empleado",
                request.id_empleado);

            command.Parameters.AddWithValue(
                "@Id_permiso",
                request.id_permiso);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok("Permiso Removido");
        }
        catch (SqlException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }


    [HttpGet("employee/{id}")]
    public async Task<IActionResult>
    GetEmployeePermissions(int id)
    {
        var permissions = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ListarPermisosEmpleado",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_empleado",
            id);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            permissions.Add(new
            {
                IdPermiso =
                    reader["id_permiso"],

                Nombre =
                    reader["nombre_permiso"],

                Descripcion =
                    reader["descripcion"]
            });
        }

        return Ok(permissions);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePermission(
        int id)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_EliminarPermiso",
                connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Id_permiso",
                id);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message =
                    "Permiso eliminado correctamente."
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