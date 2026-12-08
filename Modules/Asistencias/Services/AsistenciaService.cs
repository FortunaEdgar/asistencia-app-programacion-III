using AsistenciaApp.Modules.Asistencias.Dtos;
using AsistenciaApp.Modules.Asistencias.Entities;
using AsistenciaApp.Modules.Asistencias.Repositories;

namespace AsistenciaApp.Modules.Asistencias.Services;

public class AsistenciaService(AsistenciaRepository asistenciaRepository)
{
    private static readonly TimeOnly HoraOficialEntrada = new(8, 0);
    private const int MinutosTolerancia = 10;

    private readonly AsistenciaRepository _asistenciaRepository = asistenciaRepository;

    public List<AsistenciaResponseDto> FindAll()
    {
        return _asistenciaRepository.FindAll().Select(AsistenciaResponseDto.Desde).ToList();
    }

    public AsistenciaResponseDto? FindOne(Guid id)
    {
        var asistencia = _asistenciaRepository.FindOne(id);
        return asistencia is null ? null : AsistenciaResponseDto.Desde(asistencia);
    }

    public bool ExisteEmpleado(Guid empleadoId) => _asistenciaRepository.ExisteEmpleado(empleadoId);

    public bool ExisteRegistro(Guid empleadoId, DateOnly fecha, Guid? excluirId = null)
    {
        return _asistenciaRepository.ExisteRegistro(empleadoId, fecha, excluirId);
    }

    public AsistenciaResponseDto Create(CrearAsistenciaDto dto)
    {
        var asistencia = new Asistencia
        {
            EmpleadoId = dto.EmpleadoId!.Value,
            Fecha = dto.Fecha!.Value,
            HoraEntrada = dto.HoraEntrada!.Value,
            HoraSalida = dto.HoraSalida,
            Observacion = dto.Observacion?.Trim(),
            Estado = CalcularEstado(dto.HoraEntrada!.Value)
        };

        _asistenciaRepository.Create(asistencia);

        return FindOne(asistencia.Id)!;
    }

    public AsistenciaResponseDto? Update(Guid id, ActualizarAsistenciaDto dto)
    {
        var asistencia = _asistenciaRepository.FindOne(id);
        if (asistencia is null) return null;

        if (dto.EmpleadoId is not null) asistencia.EmpleadoId = dto.EmpleadoId.Value;
        if (dto.Fecha is not null) asistencia.Fecha = dto.Fecha.Value;
        if (dto.HoraSalida is not null) asistencia.HoraSalida = dto.HoraSalida;
        if (dto.Observacion is not null) asistencia.Observacion = dto.Observacion.Trim();
        if (dto.HoraEntrada is not null)
        {
            asistencia.HoraEntrada = dto.HoraEntrada.Value;
            asistencia.Estado = CalcularEstado(dto.HoraEntrada.Value);
        }

        _asistenciaRepository.Update(asistencia);
        return FindOne(id);
    }

    public bool Remove(Guid id)
    {
        var asistencia = _asistenciaRepository.FindOne(id);
        if (asistencia is null) return false;

        _asistenciaRepository.Remove(asistencia);
        return true;
    }

    private static string CalcularEstado(TimeOnly horaEntrada)
    {
        var limite = HoraOficialEntrada.AddMinutes(MinutosTolerancia);
        return horaEntrada <= limite ? "Presente" : "Tardanza";
    }
}