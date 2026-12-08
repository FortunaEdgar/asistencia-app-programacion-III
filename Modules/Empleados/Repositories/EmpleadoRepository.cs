using AsistenciaApp.Data;
using AsistenciaApp.Modules.Empleados.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsistenciaApp.Modules.Empleados.Repositories;

public class EmpleadoRepository(AppDbContext dbContext)
{
    private readonly AppDbContext _dbContext = dbContext;

    public List<Empleado> FindAll()
    {
        return _dbContext.Empleados
            .AsNoTracking()
            .OrderBy(e => e.Codigo)
            .ToList();
    }

    public Empleado? FindOne(Guid id)
    {
        return _dbContext.Empleados.FirstOrDefault(e => e.Id == id);
    }

    public Empleado? FindOneConAsistencias(Guid id)
    {
        return _dbContext.Empleados
            .AsNoTracking()
            .Include(e => e.Asistencias.OrderByDescending(a => a.Fecha))
            .FirstOrDefault(e => e.Id == id);
    }

    public bool ExisteCodigo(string codigo)
    {
        var valor = codigo.Trim().ToUpper();
        return _dbContext.Empleados.Any(e => e.Codigo.ToUpper() == valor);
    }

    public bool TieneAsistencias(Guid id)
    {
        return _dbContext.Asistencias.Any(a => a.EmpleadoId == id);
    }

    public void Create(Empleado empleado)
    {
        _dbContext.Empleados.Add(empleado);
        _dbContext.SaveChanges();
    }

    public void Remove(Empleado empleado)
    {
        _dbContext.Empleados.Remove(empleado);
        _dbContext.SaveChanges();
    }
}