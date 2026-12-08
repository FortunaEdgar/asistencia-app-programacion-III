using AsistenciaApp.Modules.Asistencias.Entities;
using AsistenciaApp.Modules.Empleados.Dtos;

namespace AsistenciaApp.Modules.Asistencias.Dtos;

public class AsistenciaResponseDto
{
    public Guid Id { get; set; }
    public EmpleadoResponseDto Empleado { get; set; } = null!;
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraEntrada { get; set; }
    public TimeOnly? HoraSalida { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Observacion { get; set; }

    public static AsistenciaResponseDto Desde(Asistencia a) => new()
    {
        Id = a.Id,
        Empleado = EmpleadoResponseDto.Desde(a.Empleado),
        Fecha = a.Fecha,
        HoraEntrada = a.HoraEntrada,
        HoraSalida = a.HoraSalida,
        Estado = a.Estado,
        Observacion = a.Observacion
    };
}