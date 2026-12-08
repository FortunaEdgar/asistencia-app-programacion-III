using AsistenciaApp.Modules.Asistencias.Entities;

namespace AsistenciaApp.Modules.Empleados.Entities;

public class Empleado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Codigo { get; set; }
    public required string Nombre { get; set; }
    public required string Apellido { get; set; }
    public required string Cargo { get; set; }

    public ICollection<Asistencia> Asistencias { get; set; } = [];
}
