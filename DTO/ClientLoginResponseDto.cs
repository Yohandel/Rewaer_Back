public class ClientLoginResponseDto
{
    public string Token { get; set; } = string.Empty;

    public int ClientId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;
}