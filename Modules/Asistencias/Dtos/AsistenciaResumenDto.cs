using AsistenciaApp.Modules.Asistencias.Entities;

namespace AsistenciaApp.Modules.Asistencias.Dtos;

public class AsistenciaResumenDto
{
    public Guid Id { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraEntrada { get; set; }
    public TimeOnly? HoraSalida { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Observacion { get; set; }

    public static AsistenciaResumenDto Desde(Asistencia a) => new()
    {
        Id = a.Id,
        Fecha = a.Fecha,
        HoraEntrada = a.HoraEntrada,
        HoraSalida = a.HoraSalida,
        Estado = a.Estado,
        Observacion = a.Observacion
    };
}