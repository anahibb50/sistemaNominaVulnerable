using Microsoft.EntityFrameworkCore;
using Sistema.Auto.Nomina.API.Models;

namespace Sistema.Auto.Nomina.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Password).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Rol).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Estado).HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.ToTable("Empleados");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Cedula).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Nombres).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Apellidos).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Cargo).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Departamento).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Salario).HasColumnType("numeric(18,2)");
            entity.Property(x => x.Estado).HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.Cedula).IsUnique();
            entity.HasIndex(x => x.UsuarioId).IsUnique();

            entity.HasOne(x => x.Usuario)
                .WithOne(x => x.Empleado)
                .HasForeignKey<Empleado>(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.ToTable("Asistencias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Observacion).HasMaxLength(250);
            entity.Property(x => x.Estado).HasMaxLength(20).IsRequired();

            entity.HasOne(x => x.Empleado)
                .WithMany(x => x.Asistencias)
                .HasForeignKey(x => x.EmpleadoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Auditoria>(entity =>
        {
            entity.ToTable("Auditorias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Rol).HasMaxLength(30).IsRequired();
            entity.Property(x => x.Accion).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Modulo).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Descripcion).HasMaxLength(500).IsRequired();
            entity.Property(x => x.MetodoHttp).HasMaxLength(20).IsRequired();
            entity.Property(x => x.Endpoint).HasMaxLength(250).IsRequired();
            entity.Property(x => x.IpOrigen).HasMaxLength(100).IsRequired();
        });
    }
}
