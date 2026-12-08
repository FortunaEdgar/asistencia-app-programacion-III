using AsistenciaApp.Modules.Empleados.Entities;

namespace AsistenciaApp.Modules.Asistencias.Entities;

public class Asistencia
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid EmpleadoId { get; set; }

    public Empleado Empleado { get; set; } = null!;

    public DateOnly Fecha { get; set; }
    public TimeOnly HoraEntrada { get; set; }
    public TimeOnly? HoraSalida { get; set; }
    public required string Estado { get; set; }
    public string? Observacion { get; set; }
}