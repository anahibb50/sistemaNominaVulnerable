using System.Security.Claims;
using Sistema.Auto.Nomina.API.Data;
using Sistema.Auto.Nomina.API.Models;

namespace Sistema.Auto.Nomina.API.Services;

public class AuditoriaService(AppDbContext context)
{
    public async Task RegistrarAsync(
        int? usuarioId,
        string username,
        string rol,
        string accion,
        string modulo,
        string descripcion,
        string metodoHttp,
        string endpoint,
        string ipOrigen)
    {
        var auditoria = new Auditoria
        {
            UsuarioId = usuarioId,
            Username = username,
            Rol = rol,
            Accion = accion,
            Modulo = modulo,
            Descripcion = descripcion,
            MetodoHttp = metodoHttp,
            Endpoint = endpoint,
            IpOrigen = ipOrigen,
            FechaHora = DateTime.UtcNow
        };

        context.Auditorias.Add(auditoria);
        await context.SaveChangesAsync();
    }

    public Task RegistrarDesdeHttpContextAsync(
        HttpContext httpContext,
        string accion,
        string modulo,
        string descripcion)
    {
        int? usuarioId = int.TryParse(httpContext.User.FindFirstValue("id_usuario"), out var idValue)
            ? idValue
            : null;
        var username = httpContext.User.FindFirstValue("username") ?? "anonimo";
        var rol = httpContext.User.FindFirstValue("rol") ?? "SIN_ROL";
        var metodoHttp = httpContext.Request.Method;
        var endpoint = httpContext.Request.Path.Value ?? string.Empty;
        var ipOrigen = httpContext.Connection.RemoteIpAddress?.ToString() ?? "IP_NO_DISPONIBLE";

        return RegistrarAsync(usuarioId, username, rol, accion, modulo, descripcion, metodoHttp, endpoint, ipOrigen);
    }
}
