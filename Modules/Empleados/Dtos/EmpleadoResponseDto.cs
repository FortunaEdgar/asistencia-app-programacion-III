using AsistenciaApp.Modules.Empleados.Entities;

namespace AsistenciaApp.Modules.Empleados.Dtos;

public class EmpleadoResponseDto
{
    public Guid Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;

    public static EmpleadoResponseDto Desde(Empleado empleado) => new()
    {
        Id = empleado.Id,
        Codigo = empleado.Codigo,
        Nombre = empleado.Nombre,
        Apellido = empleado.Apellido,
        Cargo = empleado.Cargo
    };
}