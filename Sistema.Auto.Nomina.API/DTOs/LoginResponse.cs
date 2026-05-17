namespace Sistema.Auto.Nomina.API.DTOs;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public int? EmpleadoId { get; set; }
}
