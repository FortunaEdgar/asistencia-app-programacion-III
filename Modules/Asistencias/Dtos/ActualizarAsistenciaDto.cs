using System.ComponentModel.DataAnnotations;

namespace AsistenciaApp.Modules.Asistencias.Dtos;

public class ActualizarAsistenciaDto
{
    public Guid? EmpleadoId { get; set; }

    public DateOnly? Fecha { get; set; }

    public TimeOnly? HoraEntrada { get; set; }

    public TimeOnly? HoraSalida { get; set; }

    [StringLength(250, ErrorMessage = "La observación no puede exceder los 250 caracteres.")]
    public string? Observacion { get; set; }

    public bool EstaVacio() =>
     EmpleadoId is null && Fecha is null && HoraEntrada is null && HoraSalida is null && Observacion is null;
}