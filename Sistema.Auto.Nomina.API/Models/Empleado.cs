namespace Sistema.Auto.Nomina.API.Models;

public class Empleado
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string Cedula { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string Cargo { get; set; } = string.Empty;

    public string Departamento { get; set; } = string.Empty;

    public decimal Salario { get; set; }

    public string Estado { get; set; } = "ACTIVO";

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public Usuario? Usuario { get; set; }

    public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
}
