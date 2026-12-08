using AsistenciaApp.Modules.Empleados.Dtos;
using AsistenciaApp.Modules.Empleados.Services;
using Microsoft.AspNetCore.Mvc;

namespace AsistenciaApp.Modules.Empleados.Controllers;

[ApiController]
[Route("api/empleados")]
public class EmpleadoController(EmpleadoService empleadoService) : ControllerBase
{
    private readonly EmpleadoService _empleadoService = empleadoService;

    [HttpGet]
    public IActionResult FindAll()
    {
        return Ok(_empleadoService.FindAll());
    }

    [HttpGet("{id:guid}")]
    public IActionResult FindOne(Guid id)
    {
        var empleado = _empleadoService.FindOne(id);
        if (empleado is null)
        {
            return NotFound(new { mensaje = $"No existe un empleado con el id {id}." });
        }
        return Ok(empleado);
    }

    [HttpGet("{id:guid}/asistencias")]
    public IActionResult FindAsistencias(Guid id)
    {
        var resultado = _empleadoService.FindAsistencias(id);
        if (resultado is null)
        {
            return NotFound(new { mensaje = $"No existe un empleado con el id {id}." });
        }
        return Ok(resultado);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CrearEmpleadoDto dto)
    {
        if (_empleadoService.ExisteCodigo(dto.Codigo))
        {
            return Conflict(new { mensaje = $"Ya existe un empleado con el codigo {dto.Codigo.Trim().ToUpper()}." });
        }

        var nuevo = _empleadoService.Create(dto);
        return CreatedAtAction(nameof(FindOne), new { id = nuevo.Id }, nuevo);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Remove(Guid id)
    {
        if (_empleadoService.FindOne(id) is null)
        {
            return NotFound(new { mensaje = $"No existe un empleado con el id {id}." });
        }

        if (_empleadoService.TieneAsistencias(id))
        {
            return Conflict(new { mensaje = "No se puede eliminar el empleado porque tiene asistencias registradas." });
        }

        _empleadoService.Remove(id);
        return Ok(new { mensaje = $"Empleado con id {id} eliminado correctamente." });
    }
}