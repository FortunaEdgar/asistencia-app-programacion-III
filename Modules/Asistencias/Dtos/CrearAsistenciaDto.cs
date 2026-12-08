using System.ComponentModel.DataAnnotations;

namespace AsistenciaApp.Modules.Asistencias.Dtos;

public class CrearAsistenciaDto
{
    [Required(ErrorMessage = "El empleado es obligatorio.")]
    public Guid? EmpleadoId { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateOnly? Fecha { get; set; }

    [Required(ErrorMessage = "La hora de entrada es obligatoria.")]
    public TimeOnly? HoraEntrada { get; set; }

    public TimeOnly? HoraSalida { get; set; }

    [StringLength(250, ErrorMessage = "La observación no puede exceder los 250 caracteres.")]
    public string? Observacion { get; set; }
}