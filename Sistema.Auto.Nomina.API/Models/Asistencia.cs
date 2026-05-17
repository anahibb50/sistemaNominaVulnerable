namespace Sistema.Auto.Nomina.API.Models;

public class Asistencia
{
    public int Id { get; set; }

    public int EmpleadoId { get; set; }

    public DateTime FechaHoraEntrada { get; set; }

    public DateTime? FechaHoraSalida { get; set; }

    public string? Observacion { get; set; }

    public string Estado { get; set; } = "ACTIVO";

    public Empleado? Empleado { get; set; }
}
