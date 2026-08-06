public class EmpployeeLoginResponseDTO
{
    public string Token { get; set; } = string.Empty;

    public int EmployeeId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}