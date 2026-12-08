using AsistenciaApp.Modules.Asistencias.Entities;
using AsistenciaApp.Modules.Empleados.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsistenciaApp.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    private static readonly Guid EmpleadoAnaId = Guid.Parse("3b9d6c1e-7a2f-4e8b-9c5d-2f1a0e4b6c01");
    private static readonly Guid EmpleadoLuisId = Guid.Parse("3b9d6c1e-7a2f-4e8b-9c5d-2f1a0e4b6c02");

    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Codigo).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Nombre).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Apellido).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Cargo).HasMaxLength(60).IsRequired();

            entity.HasIndex(e => e.Codigo).IsUnique();

            entity.HasData(
                new { Id = EmpleadoAnaId, Codigo = "EMP-001", Nombre = "Ana", Apellido = "Martinez", Cargo = "Analista de Recursos Humanos" },
                new { Id = EmpleadoLuisId, Codigo = "EMP-002", Nombre = "Luis", Apellido = "Perez", Cargo = "Tecnico de Soporte" }
            );
        });

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Estado).HasMaxLength(20).IsRequired();
            entity.Property(a => a.Observacion).HasMaxLength(250);

            entity.HasOne(a => a.Empleado)
                .WithMany(e => e.Asistencias)
                .HasForeignKey(a => a.EmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new { a.EmpleadoId, a.Fecha }).IsUnique();

            entity.HasData(
                new Asistencia
                {
                    Id = Guid.Parse("8f1c2b7a-3d4e-4f5a-9b6c-1a2b3c4d5e01"),
                    EmpleadoId = EmpleadoAnaId,
                    Fecha = new DateOnly(2026, 10, 19),
                    HoraEntrada = new TimeOnly(7, 55),
                    HoraSalida = new TimeOnly(17, 0),
                    Estado = "Presente"
                },
                new Asistencia
                {
                    Id = Guid.Parse("8f1c2b7a-3d4e-4f5a-9b6c-1a2b3c4d5e02"),
                    EmpleadoId = EmpleadoLuisId,
                    Fecha = new DateOnly(2026, 10, 19),
                    HoraEntrada = new TimeOnly(8, 25),
                    Estado = "Tardanza",
                    Observacion = "Problemas de transporte"
                }
            );
        });
    }
}