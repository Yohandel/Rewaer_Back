using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ReWear.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public DashboardController(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        using SqlConnection connection = new(
            _configuration.GetConnectionString(
                "DefaultConnection"));

        using SqlCommand command = new(
            "sp_DashboardResumen",
            connection);

        command.CommandType =
            CommandType.StoredProcedure;

        await connection.OpenAsync();

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return NotFound();

        var dashboard = new DashboardDto
        {
            TotalClientes =
                Convert.ToInt32(
                    reader["TotalClientes"]),

            TotalEmpleados =
                Convert.ToInt32(
                    reader["TotalEmpleados"]),

            TotalArticulos =
                Convert.ToInt32(
                    reader["TotalArticulos"]),

            VentasTotales =
                Convert.ToDecimal(
                    reader["VentasTotales"]),

            PedidosPendientes =
                Convert.ToInt32(
                    reader["PedidosPendientes"]),

            PedidosCompletados =
                Convert.ToInt32(
                    reader["PedidosCompletados"]),

            ArticulosSinStock =
                Convert.ToInt32(
                    reader["ArticulosSinStock"])
        };

        return Ok(dashboard);
    }
}