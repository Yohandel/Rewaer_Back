public class Employee
{
    public int id_empleado { get; set; }

    public string nombre { get; set; } = string.Empty;

    public string apellido { get; set; } = string.Empty;

    public string email { get; set; } = string.Empty;

    public string telefono { get; set; } = string.Empty;

    public string contrasena { get; set; } = string.Empty;

    public DateTime fecha_ingreso { get; set; }

    public string estado_laboral { get; set; } = string.Empty;

    public int id_rol { get; set; }

    public string direccion { get; set; } = string.Empty;
}