using System.Data;
using Microsoft.Data.SqlClient;
using ReWear.API.Data;


namespace ReWear.API.Repositories;

public class AuthRepository
{
    private readonly SqlConnectionFactory _factory;

    public AuthRepository(SqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<AuthenticatedEmployee?> LoginEmployee(string email)
    {
        using var connection = _factory.CreateConnection();

        using var command = new SqlCommand(
            "sp_LoginEmpleado",
            connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Email",
            email);

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new AuthenticatedEmployee
        {
            Id = Convert.ToInt32(reader["id_empleado"]),
            Nombre = reader["nombre"].ToString()!,
            Email = reader["email"].ToString()!,
            Contrasena = reader["contrasena"].ToString()!,
            Rol = reader["nombre_rol"].ToString()!
        };
    }

    public async Task<AuthenticatedClient?> LoginClient(string email)
    {
        using var connection = _factory.CreateConnection();

        using var command = new SqlCommand(
            "sp_LoginCliente",
            connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Email",
            email);

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new AuthenticatedClient
        {
            Id = Convert.ToInt32(reader["id_cliente"]),
            Nombre = reader["nombre"].ToString()!,
            Email = reader["email"].ToString()!,
            Contrasena = reader["contrasena"].ToString()!,
            Apellido = reader["apellido"].ToString()!
        };
    }
}