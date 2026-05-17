namespace Sistema.Auto.Nomina.API.Models;

public class Auditoria
{
    public int Id { get; set; }

    public int? UsuarioId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Rol { get; set; } = string.Empty;

    public string Accion { get; set; } = string.Empty;

    public string Modulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string MetodoHttp { get; set; } = string.Empty;

    public string Endpoint { get; set; } = string.Empty;

    public string IpOrigen { get; set; } = string.Empty;

    public DateTime FechaHora { get; set; } = DateTime.UtcNow;
}
