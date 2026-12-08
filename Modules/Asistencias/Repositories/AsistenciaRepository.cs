using AsistenciaApp.Data;
using AsistenciaApp.Modules.Asistencias.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsistenciaApp.Modules.Asistencias.Repositories;

public class AsistenciaRepository(AppDbContext dbContext)
{
    private readonly AppDbContext _dbContext = dbContext;

    public List<Asistencia> FindAll()
    {
        return _dbContext.Asistencias
            .AsNoTracking()
            .Include(a => a.Empleado)
            .OrderByDescending(a => a.Fecha)
            .ThenBy(a => a.Empleado.Codigo)
            .ToList();
    }

    public Asistencia? FindOne(Guid id)
    {
        return _dbContext.Asistencias
            .Include(a => a.Empleado)
            .FirstOrDefault(a => a.Id == id);
    }

    public bool ExisteEmpleado(Guid empleadoId)
    {
        return _dbContext.Empleados.Any(e => e.Id == empleadoId);
    }

    public bool ExisteRegistro(Guid empleadoId, DateOnly fecha, Guid? excluirId = null)
    {
        return _dbContext.Asistencias.Any(a =>
            a.EmpleadoId == empleadoId &&
            a.Fecha == fecha &&
            a.Id != excluirId);
    }

    public void Create(Asistencia asistencia)
    {
        _dbContext.Asistencias.Add(asistencia);
        _dbContext.SaveChanges();
    }

    public void Update(Asistencia asistencia)
    {
        _dbContext.SaveChanges();
    }

    public void Remove(Asistencia asistencia)
    {
        _dbContext.Asistencias.Remove(asistencia);
        _dbContext.SaveChanges();
    }
}