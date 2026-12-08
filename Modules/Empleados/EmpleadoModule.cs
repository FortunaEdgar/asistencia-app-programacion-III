using AsistenciaApp.Modules.Empleados.Repositories;
using AsistenciaApp.Modules.Empleados.Services;

namespace AsistenciaApp.Modules.Empleados;

public static class EmpleadoModule
{
    public static IServiceCollection AddEmpleadosModule(this IServiceCollection services)
    {
        services.AddScoped<EmpleadoRepository>();
        services.AddScoped<EmpleadoService>();
        return services;
    }
}