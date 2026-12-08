using AsistenciaApp.Modules.Asistencias.Dtos;

namespace AsistenciaApp.Modules.Empleados.Dtos;

public class EmpleadoAsistenciasDto
{
    public EmpleadoResponseDto Empleado { get; set; } = null!;
    public int TotalAsistencias { get; set; }
    public List<AsistenciaResumenDto> Asistencias { get; set; } = [];
}