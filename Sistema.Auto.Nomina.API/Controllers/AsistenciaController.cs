using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Auto.Nomina.API.Data;
using Sistema.Auto.Nomina.API.Models;
using Sistema.Auto.Nomina.API.Services;

namespace Sistema.Auto.Nomina.API.Controllers;

[ApiController]
[Route("api/asistencia")]
[Authorize(Roles = "EMPLEADO,ADMINISTRADOR")]
public class AsistenciaController(AppDbContext context, AuditoriaService auditoriaService) : ControllerBase
{
    [HttpPost("registrar")]
    public async Task<IActionResult> RegistrarAsistencia()
    {
        var empleadoIdClaim = User.FindFirst("empleado_id")?.Value;
        if (!int.TryParse(empleadoIdClaim, out var empleadoId))
        {
            return BadRequest(new { mensaje = "El usuario autenticado no tiene empleado asociado." });
        }

        var asistencia = new Asistencia
        {
            EmpleadoId = empleadoId,
            FechaHoraEntrada = DateTime.UtcNow,
            Estado = "ACTIVO",
            Observacion = "Registro de entrada generado desde la API."
        };

        context.Asistencias.Add(asistencia);
        await context.SaveChangesAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "REGISTRO_ASISTENCIA",
            "ASISTENCIA",
            $"Se registro la asistencia {asistencia.Id} para el empleado {empleadoId}.");

        return Ok(new
        {
            mensaje = "Asistencia registrada correctamente.",
            asistencia.Id,
            asistencia.EmpleadoId,
            asistencia.FechaHoraEntrada,
            asistencia.Estado
        });
    }

    [HttpGet("mis-registros")]
    public async Task<IActionResult> ObtenerMisRegistros()
    {
        var empleadoIdClaim = User.FindFirst("empleado_id")?.Value;
        if (!int.TryParse(empleadoIdClaim, out var empleadoId))
        {
            return BadRequest(new { mensaje = "El usuario autenticado no tiene empleado asociado." });
        }

        var registros = await context.Asistencias
            .Where(x => x.EmpleadoId == empleadoId)
            .OrderByDescending(x => x.FechaHoraEntrada)
            .Select(x => new
            {
                x.Id,
                x.FechaHoraEntrada,
                x.FechaHoraSalida,
                x.Observacion,
                x.Estado
            })
            .ToListAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "CONSULTA_MIS_ASISTENCIAS",
            "ASISTENCIA",
            $"Consulta de registros de asistencia para el empleado {empleadoId}.");

        return Ok(registros);
    }
}
