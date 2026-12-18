using Microsoft.EntityFrameworkCore;
using SGCP.Domain;
using SGCP.Models;

namespace SGCP.Services;

/// <summary>Gestión de calendarios FIAD (SRS RF-02 a RF-05).</summary>
public class CalendarioService(IDbContextFactory<SgcpDbContext> factory, IUsuarioActual usuario, ILogger<CalendarioService> logger)
    : ServicioBase(factory, usuario, logger)
{
    /// <summary>RF-05: listado ordenado por nombre de forma descendente.</summary>
    public async Task<List<CalendariosFiad>> ListarAsync()
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.CalendariosFiads.AsNoTracking()
            .OrderByDescending(c => c.NombreCalendario)
            .ToListAsync();
    }

    public async Task<CalendariosFiad?> ObtenerAsync(int id)
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.CalendariosFiads.AsNoTracking().FirstOrDefaultAsync(c => c.IdCalendario == id);
    }

    /// <summary>Indica si el calendario tiene algún periodo finalizado (RF-03).</summary>
    public async Task<bool> TienePeriodoFinalizadoAsync(int id)
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.Periodos.AnyAsync(p => p.IdCalendario == id && p.EstadoPeriodo == EstadosPeriodo.Finalizado);
    }

    public Task<Resultado> GuardarAsync(CalendariosFiad datos) => EscribirAsync(async db =>
    {
        var errores = new List<ErrorValidacion>();
        var nombre = datos.NombreCalendario?.Trim();
        var estado = string.IsNullOrWhiteSpace(datos.EstadoCalendario) ? EstadosCalendario.Inactivo : datos.EstadoCalendario;

        if (string.IsNullOrWhiteSpace(nombre))
            errores.Add(new("Nombre", "El nombre está vacío", "Capture el nombre del calendario"));
        else if (nombre.Length > 150)
            errores.Add(new("Nombre", "El nombre excede 150 caracteres", "Use un nombre más corto"));
        if (datos.Anio is null)
            errores.Add(new("Año", "No se ha capturado el año", "Seleccione el año del calendario"));
        else if (datos.Anio is < 2000 or > 2100)
            errores.Add(new("Año", "El año está fuera del rango 2000 a 2100", "Capture un año válido"));
        if (!EstadosCalendario.Todos.Contains(estado))
            errores.Add(new("Estado", "El estado no es válido", "Elija Activo o Inactivo"));
        if (errores.Count > 0) return Resultado.Falla(errores);

        var esNuevo = datos.IdCalendario == 0;
        CalendariosFiad entidad;
        if (esNuevo)
        {
            entidad = new CalendariosFiad();
            db.CalendariosFiads.Add(entidad);
        }
        else
        {
            entidad = await db.CalendariosFiads.FirstOrDefaultAsync(c => c.IdCalendario == datos.IdCalendario)
                      ?? throw new KeyNotFoundException();
            if (await db.Periodos.AnyAsync(p => p.IdCalendario == entidad.IdCalendario && p.EstadoPeriodo == EstadosPeriodo.Finalizado))
                return Resultado.Falla("Calendario", "El calendario contiene un periodo cerrado y no puede ser editado",
                    "Los calendarios con periodos finalizados son de sólo lectura");
        }

        if (await db.CalendariosFiads.AnyAsync(c => c.NombreCalendario == nombre && c.IdCalendario != datos.IdCalendario))
            errores.Add(new("Nombre", $"Ya existe un calendario llamado \"{nombre}\"", "Use un nombre distinto"));
        if (await db.CalendariosFiads.AnyAsync(c => c.Anio == datos.Anio && c.IdCalendario != datos.IdCalendario))
            errores.Add(new("Año", $"El año {datos.Anio} ya está registrado en otro calendario", "Elija otro año o edite el calendario existente"));
        if (estado == EstadosCalendario.Activo)
        {
            var otro = await db.CalendariosFiads
                .Where(c => c.EstadoCalendario == EstadosCalendario.Activo && c.IdCalendario != datos.IdCalendario)
                .Select(c => c.NombreCalendario).FirstOrDefaultAsync();
            if (otro is not null)
                errores.Add(new("Estado", $"Ya existe un calendario activo: {otro}", "Desactive ese calendario primero o guarde éste como Inactivo"));
        }
        if (errores.Count > 0) return Resultado.Falla(errores);

        entidad.NombreCalendario = nombre!;
        entidad.Anio = datos.Anio;
        entidad.EstadoCalendario = estado;
        await db.SaveChangesAsync();
        return Resultado.Ok(esNuevo ? "Calendario creado con éxito" : "Calendario actualizado con éxito");
    });

    /// <summary>RF-04: elimina sólo si no tiene periodos asociados.</summary>
    public Task<Resultado> EliminarAsync(int id) => EscribirAsync(async db =>
    {
        var entidad = await db.CalendariosFiads.FirstOrDefaultAsync(c => c.IdCalendario == id);
        if (entidad is null)
            return Resultado.Falla("Calendario", "El calendario ya no existe", "Actualice el listado");

        var periodos = await db.Periodos.CountAsync(p => p.IdCalendario == id);
        if (periodos > 0)
            return Resultado.Falla("Calendario", $"El calendario tiene {periodos} periodo(s) asociados",
                "Elimine o reasigne sus periodos antes de eliminar el calendario");

        db.CalendariosFiads.Remove(entidad);
        await db.SaveChangesAsync();
        return Resultado.Ok("Calendario eliminado con éxito");
    });
}
