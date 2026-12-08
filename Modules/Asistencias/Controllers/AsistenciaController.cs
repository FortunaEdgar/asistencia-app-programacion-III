using AsistenciaApp.Modules.Asistencias.Dtos;
using AsistenciaApp.Modules.Asistencias.Services;
using Microsoft.AspNetCore.Mvc;

namespace AsistenciaApp.Modules.Asistencias.Controllers;

[ApiController]
[Route("api/asistencias")]
public class AsistenciaController(AsistenciaService asistenciaService) : ControllerBase
{
    private readonly AsistenciaService _asistenciaService = asistenciaService;

    [HttpGet]
    public IActionResult FindAll()
    {
        return Ok(_asistenciaService.FindAll());
    }

    [HttpGet("{id:guid}")]
    public IActionResult FindOne(Guid id)
    {
        var asistencia = _asistenciaService.FindOne(id);
        if (asistencia is null)
        {
            return NotFound(new { mensaje = $"No existe una asistencia con el id {id}." });
        }
        return Ok(asistencia);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CrearAsistenciaDto dto)
    {
        var empleadoId = dto.EmpleadoId!.Value;

        if (!_asistenciaService.ExisteEmpleado(empleadoId))
        {
            return NotFound(new { mensaje = $"No existe un empleado con el id {empleadoId}." });
        }

        if (dto.Fecha > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { mensaje = "No se puede registrar asistencias con fecha futura." });
        }

        if (dto.HoraSalida is not null && dto.HoraSalida <= dto.HoraEntrada)
        {
            return BadRequest(new { mensaje = "La hora de salida debe ser mayor que la hora de entrada." });
        }

        if (_asistenciaService.ExisteRegistro(empleadoId, dto.Fecha!.Value))
        {
            return BadRequest(new { mensaje = "Ya existe un registro de asistencia para este empleado en la fecha especificada." });
        }

        var nueva = _asistenciaService.Create(dto);
        return CreatedAtAction(nameof(FindOne), new { id = nueva.Id }, nueva);
    }

    [HttpPatch("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] ActualizarAsistenciaDto dto)
    {
        if (dto.EstaVacio())
        {
            return BadRequest(new { mensaje = "No se proporcionaron campos para actualizar." });
        }

        var actual = _asistenciaService.FindOne(id);
        if (actual is null)
        {
            return NotFound(new { mensaje = $"No existe una asistencia con el id {id}." });
        }

        if (dto.EmpleadoId is not null && !_asistenciaService.ExisteEmpleado(dto.EmpleadoId.Value))
        {
            return NotFound(new { mensaje = $"No existe un empleado con el id {dto.EmpleadoId}." });
        }

        var empleadoId = dto.EmpleadoId ?? actual.Empleado.Id;
        var fecha = dto.Fecha ?? actual.Fecha;
        var entrada = dto.HoraEntrada ?? actual.HoraEntrada;
        var salida = dto.HoraSalida ?? actual.HoraSalida;

        if (fecha > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { mensaje = "No se puede registrar asistencias con fecha futura." });
        }

        if (salida is not null && salida <= entrada)
        {
            return BadRequest(new { mensaje = "La hora de salida debe ser mayor que la hora de entrada." });
        }

        if (_asistenciaService.ExisteRegistro(empleadoId, fecha, id))
        {
            return BadRequest(new { mensaje = "Ya existe un registro de asistencia para este empleado en la fecha especificada." });
        }

        return Ok(_asistenciaService.Update(id, dto));
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Remove(Guid id)
    {
        if (!_asistenciaService.Remove(id))
        {
            return NotFound(new { mensaje = $"No existe una asistencia con el id {id}." });
        }
        return Ok(new { mensaje = $"Asistencia con id {id} eliminada correctamente." });
    }
}