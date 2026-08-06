using ReWear.API.Repositories;

namespace ReWear.API.Services;

public class AuthService
{
    private readonly AuthRepository _repository;
    private readonly JwtService _jwtService;

    public AuthService(
        AuthRepository repository,
        JwtService jwtService)
    {
        _repository = repository;
        _jwtService = jwtService;
    }

    public async Task<EmpployeeLoginResponseDTO?> LoginEmployee(
        LoginRequestDto request)
    {
        var employee =
            await _repository.LoginEmployee(
                request.Email);

        if (employee is null)
            return null;

        bool validPassword;

        if (employee.Contrasena.StartsWith("$2"))
        {
            validPassword =
                BCrypt.Net.BCrypt.Verify(
                    request.Contrasena,
                    employee.Contrasena);
        }
        else
        {
            validPassword =
                employee.Contrasena ==
                request.Contrasena;
        }

        if (!validPassword)
            return null;

        var token =
            _jwtService.GenerateToken(employee);

        return new EmpployeeLoginResponseDTO
        {
            Token = token,
            EmployeeId = employee.Id,
            Nombre = employee.Nombre,
            Email = employee.Email,
            Rol = employee.Rol,
            Estado = employee.Estado
        };
    }

    public async Task<ClientLoginResponseDto?> LoginClient(
        LoginRequestDto request)
    {
        var client =
            await _repository.LoginClient(
                request.Email);

        if (client is null)
            return null;

        bool validPassword;

        if (client.Contrasena.StartsWith("$2"))
        {
            validPassword =
                BCrypt.Net.BCrypt.Verify(
                    request.Contrasena,
                    client.Contrasena);
        }
        else
        {
            validPassword =
                client.Contrasena == request.Contrasena;
        }

        if (!validPassword)
            return null;

        var token =
            _jwtService.GenerateClientToken(client);

        return new ClientLoginResponseDto
        {
            Token = token,
            ClientId = client.Id,
            Nombre = client.Nombre,
            Apellido = client.Apellido,
            Email = client.Email,
            Estado = client.Estado
        };
    }
}