namespace Sistema.Auto.Nomina.API.Models;

public class Usuario
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    // VULNERABILIDAD INTENCIONAL: contrasena en texto plano para simplificar el laboratorio.
    public string Password { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public string Estado { get; set; } = "ACTIVO";

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public Empleado? Empleado { get; set; }
}
