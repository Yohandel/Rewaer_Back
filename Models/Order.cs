public class Order
{
    public int id_pedido { get; set; }

    public int id_cliente { get; set; }

    public DateTime fecha_pedido { get; set; }

    public decimal total { get; set; }

    public string estado { get; set; } = "";
}