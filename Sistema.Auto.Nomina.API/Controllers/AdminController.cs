using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Auto.Nomina.API.Data;
using Sistema.Auto.Nomina.API.DTOs;
using Sistema.Auto.Nomina.API.Services;

namespace Sistema.Auto.Nomina.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "ADMINISTRADOR")]
public class AdminController(AppDbContext context, AuditoriaService auditoriaService) : ControllerBase
{
    [HttpGet("empleados")]
    public async Task<IActionResult> ObtenerEmpleados()
    {
        var empleados = await context.Empleados
            .Include(x => x.Usuario)
            .Where(x => x.Estado == "ACTIVO")
            .OrderBy(x => x.Apellidos)
            .ThenBy(x => x.Nombres)
            .Select(x => new
            {
                x.Id,
                x.Cedula,
                x.Nombres,
                x.Apellidos,
                x.Cargo,
                x.Departamento,
                x.Salario,
                x.Estado,
                Username = x.Usuario!.Username,
                Rol = x.Usuario.Rol
            })
            .ToListAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "CONSULTA_EMPLEADOS",
            "ADMINISTRACION",
            "Consulta del listado de empleados activos.");

        return Ok(empleados);
    }

    [HttpPut("empleados/{id:int}/salario")]
    public async Task<IActionResult> ActualizarSalario(int id, [FromBody] ActualizarSalarioRequest request)
    {
        var empleado = await context.Empleados.FirstOrDefaultAsync(x => x.Id == id && x.Estado == "ACTIVO");
        if (empleado is null)
        {
            return NotFound(new { mensaje = "Empleado no encontrado." });
        }

        var salarioAnterior = empleado.Salario;
        empleado.Salario = request.NuevoSalario;
        await context.SaveChangesAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "MODIFICACION_SALARIO",
            "ADMINISTRACION",
            $"Salario del empleado {empleado.Id} modificado de {salarioAnterior} a {request.NuevoSalario}.");

        return Ok(new
        {
            mensaje = "Salario actualizado correctamente.",
            empleado.Id,
            SalarioAnterior = salarioAnterior,
            NuevoSalario = empleado.Salario
        });
    }

    [HttpDelete("asistencias/{id:int}")]
    public async Task<IActionResult> EliminarAsistencia(int id)
    {
        var asistencia = await context.Asistencias
            .Include(x => x.Empleado)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (asistencia is null)
        {
            return NotFound(new { mensaje = "Asistencia no encontrada." });
        }

        asistencia.Estado = "ELIMINADO";
        await context.SaveChangesAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "ELIMINACION_LOGICA_ASISTENCIA",
            "ADMINISTRACION",
            $"Asistencia {asistencia.Id} del empleado {asistencia.EmpleadoId} marcada como ELIMINADO.");

        return Ok(new { mensaje = "Asistencia eliminada logicamente.", asistencia.Id, asistencia.Estado });
    }

    [HttpGet("auditoria")]
    public async Task<IActionResult> ObtenerAuditoria()
    {
        var auditorias = await context.Auditorias
            .OrderByDescending(x => x.FechaHora)
            .Select(x => new
            {
                x.Id,
                x.UsuarioId,
                x.Username,
                x.Rol,
                x.Accion,
                x.Modulo,
                x.Descripcion,
                x.MetodoHttp,
                x.Endpoint,
                x.IpOrigen,
                x.FechaHora
            })
            .ToListAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "CONSULTA_AUDITORIA",
            "ADMINISTRACION",
            "Consulta de registros de auditoria.");

        return Ok(auditorias);
    }

    [HttpGet("asistencias")]
    public async Task<IActionResult> ObtenerAsistencias()
    {
        var asistencias = await context.Asistencias
            .Include(x => x.Empleado)
            .ThenInclude(x => x!.Usuario)
            .OrderByDescending(x => x.FechaHoraEntrada)
            .Select(x => new
            {
                x.Id,
                x.EmpleadoId,
                Empleado = x.Empleado == null
                    ? string.Empty
                    : $"{x.Empleado.Nombres} {x.Empleado.Apellidos}",
                Username = x.Empleado != null && x.Empleado.Usuario != null ? x.Empleado.Usuario.Username : string.Empty,
                x.FechaHoraEntrada,
                x.FechaHoraSalida,
                x.Observacion,
                x.Estado
            })
            .ToListAsync();

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "CONSULTA_ASISTENCIAS_ADMIN",
            "ADMINISTRACION",
            "Consulta administrativa de asistencias.");

        return Ok(asistencias);
    }
}
