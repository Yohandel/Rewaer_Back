using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OwnerController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public OwnerController(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetOwners()
    {
        var owners = new List<object>();

        using SqlConnection connection =
            new(_configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command =
            new("sp_ListarPropietarios",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            owners.Add(new
            {
                Id = reader["id_propietario"],
                Nombre = reader["nombre"],
                Apellido = reader["apellido"],
                Email = reader["email"],
                Telefono = reader["telefono"],
                Comision = reader["porcentaje_comision"],
                Estado = reader["estado"]
            });
        }

        return Ok(owners);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOwner(
        int id)
    {
        using SqlConnection connection = new(
                _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ConsultarPropietario", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@id_cliente", id);

        await connection.OpenAsync();
        using SqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var propietario = new
            {
                Id = reader["id_propietario"],
                Nombre = reader["nombre"],
                Apellido = reader["apellido"],
                Email = reader["email"],
                Telefono = reader["telefono"],
                Porcentaje = reader["porcentaje_comision"],
                Direccion = reader["direccion"],
                Estado = reader["estado"],
            };

            return Ok(propietario);
        }
        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> CreateOwner(
    Owner owner)
    {
        using SqlConnection connection =
            new(_configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command =
            new("sp_InsertarPropietario",
                connection);

        command.CommandType =
            CommandType.StoredProcedure;


        command.Parameters.AddWithValue(
            "@Nombre",
            owner.nombre);

        command.Parameters.AddWithValue(
            "@Apellido",
            owner.apellido);

        command.Parameters.AddWithValue(
            "@Email",
            owner.email);

        command.Parameters.AddWithValue(
            "@Telefono",
            owner.telefono);

        command.Parameters.AddWithValue(
            "@Porcentaje_Comision",
            owner.porcentaje_comision);

        command.Parameters.AddWithValue(
            "@Direccion",
            owner.direccion);

        command.Parameters.AddWithValue(
            "@Estado",
            owner.estado);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOwner(
    int id,
    Owner owner)
    {
        using SqlConnection connection = new(
               _configuration.GetConnectionString(
                   "DefaultConnection"));

        using SqlCommand command = new(
            "sp_ActualizarEmpleado",
            connection);


        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue("@Id_propietario", id);
        command.Parameters.AddWithValue(
        "@Nombre",
        owner.nombre);

        command.Parameters.AddWithValue(
            "@Apellido",
            owner.apellido);

        command.Parameters.AddWithValue(
            "@Email",
            owner.email);

        command.Parameters.AddWithValue(
            "@Telefono",
            owner.telefono);

        command.Parameters.AddWithValue(
            "@Porcentaje_Comision",
            owner.porcentaje_comision);

        command.Parameters.AddWithValue(
            "@Direccion",
            owner.direccion);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePropietario(
     int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_CambiarEstadoPropietario",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Id_propietario",
            id);

        command.Parameters.AddWithValue(
            "@Estado",
            "Inactivo");

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return Ok("Propietario Inactivado correctamente");
    }
}