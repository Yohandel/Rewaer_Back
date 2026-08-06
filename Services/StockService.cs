using System.Data;
using Microsoft.Data.SqlClient;

public class StockService
{
    private readonly IConfiguration _configuration;

    public StockService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

 public async Task AddInventory(SqlConnection connection, SqlTransaction transaction, int articleId, int quantity, string ubicacion_almacen)
{
    using SqlCommand command = new("sp_InsertarInventario", connection, transaction);
    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.AddWithValue("@Id_articulo", articleId);
    command.Parameters.AddWithValue("@Cantidad", quantity);
    command.Parameters.AddWithValue("@Ubicacion_almacen", ubicacion_almacen);

    await command.ExecuteNonQueryAsync();
}
}