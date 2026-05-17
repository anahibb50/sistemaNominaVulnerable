using Microsoft.EntityFrameworkCore;
using Sistema.Auto.Nomina.API.Data;
using Sistema.Auto.Nomina.API.Models;

namespace Sistema.Auto.Nomina.API.Services;

public class SeedDataService(AppDbContext context)
{
    public async Task SeedAsync()
    {
        var adminUser = await context.Usuarios.FirstOrDefaultAsync(x => x.Username == "admin1");
        if (adminUser is null)
        {
            adminUser = new Usuario
            {
                Username = "admin1",
                Password = "Admin123",
                Rol = "ADMINISTRADOR",
                Estado = "ACTIVO",
                FechaCreacion = DateTime.UtcNow
            };
            context.Usuarios.Add(adminUser);
        }

        var empleadoUser = await context.Usuarios.FirstOrDefaultAsync(x => x.Username == "empleado1");
        if (empleadoUser is null)
        {
            empleadoUser = new Usuario
            {
                Username = "empleado1",
                Password = "Empleado123",
                Rol = "EMPLEADO",
                Estado = "ACTIVO",
                FechaCreacion = DateTime.UtcNow
            };
            context.Usuarios.Add(empleadoUser);
        }

        await context.SaveChangesAsync();

        if (!await context.Empleados.AnyAsync(x => x.UsuarioId == adminUser.Id))
        {
            context.Empleados.Add(new Empleado
            {
                UsuarioId = adminUser.Id,
                Cedula = "0101010101",
                Nombres = "Laura",
                Apellidos = "Gomez",
                Cargo = "Administradora de Nomina",
                Departamento = "Administracion",
                Salario = 1200m,
                Estado = "ACTIVO",
                FechaCreacion = DateTime.UtcNow
            });
        }

        if (!await context.Empleados.AnyAsync(x => x.UsuarioId == empleadoUser.Id))
        {
            context.Empleados.Add(new Empleado
            {
                UsuarioId = empleadoUser.Id,
                Cedula = "0202020202",
                Nombres = "Juan",
                Apellidos = "Perez",
                Cargo = "Analista de Nomina",
                Departamento = "Talento Humano",
                Salario = 650m,
                Estado = "ACTIVO",
                FechaCreacion = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
    }
}
