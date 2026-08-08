using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;


namespace ReWear.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public EmployeeController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ListarEmpleados",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            employees.Add(new
            {
                Id = reader["id_empleado"],
                Nombre = reader["nombre"],
                Apellido = reader["apellido"],
                Email = reader["email"],
                Telefono = reader["telefono"],
                Direccion = reader["direccion"],
                Estado = reader["estado_laboral"],
                RolId = reader["id_rol"],
                Rol = reader["nombre_rol"]
            });
        }

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(
    int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ConsultarEmpleado",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_empleado",
            id);

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return NotFound();

        return Ok(new
        {
            Id = reader["id_empleado"],
            Nombre = reader["nombre"],
            Apellido = reader["apellido"],
            Email = reader["email"],
            Telefono = reader["telefono"],
            Direccion = reader["direccion"],
            Estado = reader["estado_laboral"],
            RolId = reader["id_rol"],
            Rol = reader["nombre_rol"]
        });
    }


    [HttpPost]
    public async Task<IActionResult> CreateEmployee(
    [FromBody] Employee employee)
    {
        employee.contrasena = BCrypt.Net.BCrypt.HashPassword(employee.contrasena);

        using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_InsertarEmpleado", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.AddWithValue("@Nombre", employee.nombre);

        command.Parameters.AddWithValue("@Apellido", employee.apellido);

        command.Parameters.AddWithValue("@Email", employee.email);

        command.Parameters.AddWithValue("@Telefono", employee.telefono);

        command.Parameters.AddWithValue("@Contrasena", employee.contrasena);

        command.Parameters.AddWithValue("@Estado_laboral", employee.estado_laboral);

        command.Parameters.AddWithValue("@Id_rol", employee.id_rol);

        command.Parameters.AddWithValue("@Direccion", employee.direccion);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok("Empleado Creado");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(
    int id,
    [FromBody] Employee employee)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ActualizarEmpleado",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue("@Id_empleado", id);

        command.Parameters.AddWithValue("@Nombre", employee.nombre);

        command.Parameters.AddWithValue("@Apellido", employee.apellido);

        command.Parameters.AddWithValue("@Email", employee.email);

        command.Parameters.AddWithValue("@Telefono", employee.telefono);

        command.Parameters.AddWithValue("@Direccion", employee.direccion);

        command.Parameters.AddWithValue("@Id_rol", employee.id_rol);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(
    int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_CambiarEstadoEmpleado",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_empleado",
            id);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return NoContent();
    }

    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateEmployeeRole(
    int id,
    [FromBody] UpdateEmployeeRoleDto dto)
    {
        try
        {
            using SqlConnection connection = new(
                _configuration.GetConnectionString(
                    "DefaultConnection"));

            using SqlCommand command = new(
                "sp_ActualizarRolEmpleado",
                connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@Id_empleado",
                id);

            command.Parameters.AddWithValue(
                "@Id_rol",
                dto.RoleId);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message =
                    "Rol actualizado correctamente."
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

    [HttpPut("{id}/password")]
    public async Task<IActionResult> ChangePassword(
    int id,
    [FromBody] ChangePasswordDto dto)
    {
        try
        {
            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.NewPassword);

            using SqlConnection connection = new(_configuration.GetConnectionString("DefaultConnection"));

            using SqlCommand command = new("sp_ActualizarContrasenaEmpleado", connection);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Id_empleado", id);

            command.Parameters.AddWithValue("@Contrasena", passwordHash);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new
            {
                message =
                    "Contraseña actualizada correctamente."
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