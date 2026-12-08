using AsistenciaApp.Modules.Asistencias.Dtos;
using AsistenciaApp.Modules.Empleados.Dtos;
using AsistenciaApp.Modules.Empleados.Entities;
using AsistenciaApp.Modules.Empleados.Repositories;

namespace AsistenciaApp.Modules.Empleados.Services;

public class EmpleadoService(EmpleadoRepository empleadoRepository)
{
    private readonly EmpleadoRepository _empleadoRepository = empleadoRepository;

    public List<EmpleadoResponseDto> FindAll()
    {
        return _empleadoRepository.FindAll().Select(EmpleadoResponseDto.Desde).ToList();
    }

    public EmpleadoResponseDto? FindOne(Guid id)
    {
        var empleado = _empleadoRepository.FindOne(id);
        return empleado is null ? null : EmpleadoResponseDto.Desde(empleado);
    }

    public EmpleadoAsistenciasDto? FindAsistencias(Guid id)
    {
        var empleado = _empleadoRepository.FindOneConAsistencias(id);
        if (empleado is null) return null;

        return new EmpleadoAsistenciasDto
        {
            Empleado = EmpleadoResponseDto.Desde(empleado),
            TotalAsistencias = empleado.Asistencias.Count,
            Asistencias = empleado.Asistencias.Select(AsistenciaResumenDto.Desde).ToList()
        };
    }

    public bool ExisteCodigo(string codigo) => _empleadoRepository.ExisteCodigo(codigo);

    public bool TieneAsistencias(Guid id) => _empleadoRepository.TieneAsistencias(id);

    public EmpleadoResponseDto Create(CrearEmpleadoDto dto)
    {
        var empleado = new Empleado
        {
            Codigo = dto.Codigo.Trim().ToUpper(),
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Cargo = dto.Cargo.Trim()
        };

        _empleadoRepository.Create(empleado);
        return EmpleadoResponseDto.Desde(empleado);
    }

    public bool Remove(Guid id)
    {
        var empleado = _empleadoRepository.FindOne(id);
        if (empleado is null) return false;

        _empleadoRepository.Remove(empleado);
        return true;
    }
}