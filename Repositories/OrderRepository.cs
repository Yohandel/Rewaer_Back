using System.Data;
using Microsoft.Data.SqlClient;
using ReWear.API.Data;


namespace ReWear.API.Repositories;

public class OrderRepository
{
    private readonly SqlConnectionFactory _factory;

    public OrderRepository(SqlConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task CancelOrder(int orderId)
    {
        using var connection =
            _factory.CreateConnection();

        await connection.OpenAsync();

        using var transaction =
            connection.BeginTransaction();

        try
        {
            // Obtener detalle del pedido
            var details = new List<OrderDetailDto>();

            using (var detailCommand = new SqlCommand(
                @"SELECT
                id_articulo,
                cantidad
              FROM Pedido_Detalle
              WHERE id_pedido = @Id",
                connection,
                transaction))
            {
                detailCommand.Parameters.AddWithValue(
                    "@Id",
                    orderId);

                using var reader =
                    await detailCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    details.Add(
                        new OrderDetailDto
                        {
                            ArticleId =
                                Convert.ToInt32(
                                    reader["id_articulo"]),
                            Quantity =
                                Convert.ToInt32(
                                    reader["cantidad"])
                        });
                }
            }

            // Devolver stock
            foreach (var item in details)
            {
                using var stockCommand =
                    new SqlCommand(
                        "sp_AumentarStockInventario",
                        connection,
                        transaction);

                stockCommand.CommandType =
                    CommandType.StoredProcedure;

                stockCommand.Parameters.AddWithValue(
                    "@Id_articulo",
                    item.ArticleId);

                stockCommand.Parameters.AddWithValue(
                    "@CantidadAAumentar",
                    item.Quantity);

                await stockCommand.ExecuteNonQueryAsync();
            }

            // Cancelar pedido
            using (var orderCommand =
                new SqlCommand(
                    "sp_CancelarPedido",
                    connection,
                    transaction))
            {
                orderCommand.CommandType =
                    CommandType.StoredProcedure;

                orderCommand.Parameters.AddWithValue(
                    "@Id_pedido",
                    orderId);

                await orderCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}