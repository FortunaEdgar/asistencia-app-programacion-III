using System.ComponentModel.DataAnnotations;

namespace AsistenciaApp.Modules.Empleados.Dtos;

public class CrearEmpleadoDto
{
    [Required(ErrorMessage = "El codigo es obligatorio.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "El codigo debe tener entre 3 y 20 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El apellido debe tener entre 2 y 50 caracteres.")]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El cargo es obligatorio.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "El cargo debe tener entre 3 y 60 caracteres.")]
    public string Cargo { get; set; } = string.Empty;
}