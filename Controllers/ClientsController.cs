using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ReWear.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ClientsController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [Authorize]
    [HttpGet("clientes")]
    public async Task<IActionResult> GetClientes()
    {
        var clientes = new List<object>();

        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ListarClientes", connection);
        command.CommandType = CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            clientes.Add(new
            {
                Id = reader["id_cliente"],
                Nombre = reader["nombre"],
                Apellido = reader["apellido"],
                Email = reader["email"],
                Telefono = reader["telefono"],
                Direccion = reader["direccion"],
                Fecha_registro = reader["fecha_registro"],
                Estado = reader["estado"],
            });
        }

        return Ok(new { Clientes = clientes, Message = "JWT correctamente autenticado" });
    }

    [Authorize]
    [HttpGet("clientes/{id}")]
    public async Task<IActionResult> GetCliente(int id)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        using SqlCommand command = new("sp_ConsultarCliente", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@id_cliente", id);

        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            var cliente = new
            {
                Id = reader["id_cliente"],
                Nombre = reader["nombre"],
                Apellido = reader["apellido"],
                Email = reader["email"],
                Telefono = reader["telefono"],
                Direccion = reader["direccion"],
                Fecha_registro = reader["fecha_registro"],
                Estado = reader["estado"],
            };

            return Ok(cliente);
        }

        return NotFound();
    }
    [HttpPost]
    public async Task<IActionResult> CreateCliente([FromBody] Client cliente)
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString("DefaultConnection"));

        await connection.OpenAsync();

        using SqlTransaction transaction =
            connection.BeginTransaction();

        try
        {
            // Crear cliente
            using SqlCommand command = new(
                "sp_InsertarCliente",
                connection,
                transaction);

            command.CommandType =
                CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@nombre",
                cliente.nombre);

            command.Parameters.AddWithValue(
                "@apellido",
                cliente.apellido);

            command.Parameters.AddWithValue(
                "@email",
                cliente.email);

            command.Parameters.AddWithValue(
                "@telefono",
                cliente.telefono);

            command.Parameters.AddWithValue(
                "@direccion",
                cliente.direccion);

            command.Parameters.AddWithValue(
                "@contrasena",
                cliente.contrasena =
        BCrypt.Net.BCrypt.HashPassword(
            cliente.contrasena));

            command.Parameters.AddWithValue(
                "@estado",
                cliente.estado);

            int clientId = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            // Crear carrito
            using SqlCommand cartCommand = new(
                "sp_CrearCarrito",
                connection,
                transaction);

            cartCommand.CommandType =
                CommandType.StoredProcedure;

            cartCommand.Parameters.AddWithValue(
                "@Id_cliente",
                clientId);

            await cartCommand.ExecuteNonQueryAsync();

            // Confirmar todo
            await transaction.CommitAsync();

            return Ok(new
            {
                Message = "Cliente registrado correctamente",
                ClientId = clientId
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                Message = ex.Message
            });
        }
    }
}