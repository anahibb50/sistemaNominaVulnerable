using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sistema.Auto.Nomina.API.Data;
using Sistema.Auto.Nomina.API.DTOs;
using Sistema.Auto.Nomina.API.Services;

namespace Sistema.Auto.Nomina.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AppDbContext context, JwtService jwtService, AuditoriaService auditoriaService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var usuario = await context.Usuarios
            .Include(x => x.Empleado)
            .FirstOrDefaultAsync(x =>
                x.Username == request.Username &&
                x.Password == request.Password &&
                x.Estado == "ACTIVO");

        if (usuario is null)
        {
            return Unauthorized(new { mensaje = "Credenciales invalidas." });
        }

        var token = jwtService.GenerarToken(usuario, usuario.Empleado?.Id);

        await auditoriaService.RegistrarAsync(
            usuario.Id,
            usuario.Username,
            usuario.Rol,
            "INICIO_SESION_EXITOSO",
            "AUTENTICACION",
            $"El usuario {usuario.Username} inicio sesion correctamente.",
            HttpContext.Request.Method,
            HttpContext.Request.Path.Value ?? string.Empty,
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "IP_NO_DISPONIBLE");

        return Ok(new LoginResponse
        {
            Token = token,
            Username = usuario.Username,
            Rol = usuario.Rol,
            EmpleadoId = usuario.Empleado?.Id
        });
    }
}
