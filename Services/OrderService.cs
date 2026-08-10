using System.Data;
using Microsoft.Data.SqlClient;
using ReWear.API.Repositories;

public class OrderService
{
    private readonly OrderRepository _repository;

    public OrderService( OrderRepository repository)
    {
        _repository = repository;
    }

    public async Task CancelOrder(int orderId)
    {
        await _repository.CancelOrder(orderId);
    }


}