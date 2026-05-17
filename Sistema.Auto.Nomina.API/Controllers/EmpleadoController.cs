using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Auto.Nomina.API.Data;
using Sistema.Auto.Nomina.API.Services;

namespace Sistema.Auto.Nomina.API.Controllers;

[ApiController]
[Route("api/empleado")]
[Authorize]
public class EmpleadoController(AppDbContext context, AuditoriaService auditoriaService) : ControllerBase
{
    [HttpGet("perfil")]
    public async Task<IActionResult> ObtenerPerfil()
    {
        var usuarioIdClaim = User.FindFirst("id_usuario")?.Value;
        if (!int.TryParse(usuarioIdClaim, out var usuarioId))
        {
            return Unauthorized(new { mensaje = "Token invalido." });
        }

        var empleado = await context.Empleados
            .Include(x => x.Usuario)
            .Where(x => x.UsuarioId == usuarioId && x.Estado == "ACTIVO")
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
                x.FechaCreacion,
                Username = x.Usuario!.Username,
                Rol = x.Usuario.Rol
            })
            .FirstOrDefaultAsync();

        if (empleado is null)
        {
            return NotFound(new { mensaje = "No se encontro un empleado asociado al usuario autenticado." });
        }

        await auditoriaService.RegistrarDesdeHttpContextAsync(
            HttpContext,
            "CONSULTA_PERFIL",
            "EMPLEADO",
            $"Consulta de perfil del empleado con id {empleado.Id}.");

        return Ok(empleado);
    }
}
