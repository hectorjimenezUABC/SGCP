using Microsoft.EntityFrameworkCore;
using SGCP.Domain;
using SGCP.Models;

namespace SGCP.Services;

/// <summary>Eventos FIAD dentro de un periodo (SRS RF-14 a RF-17).</summary>
public class EventoService(IDbContextFactory<SgcpDbContext> factory, IUsuarioActual usuario, ILogger<EventoService> logger)
    : ServicioBase(factory, usuario, logger)
{
    /// <summary>RF-17: eventos ordenados por fecha ascendente, opcionalmente de un periodo.</summary>
    public async Task<List<EventosFiad>> ListarAsync(int? idPeriodo = null)
    {
        await using var db = await Factory.CreateDbContextAsync();
        var q = db.EventosFiads.AsNoTracking().Include(e => e.IdPeriodoNavigation).AsQueryable();
        if (idPeriodo is not null) q = q.Where(e => e.IdPeriodo == idPeriodo);
        return await q.OrderBy(e => e.FechaInicio).ThenBy(e => e.HoraInicio).ToListAsync();
    }

    public async Task<EventosFiad?> ObtenerAsync(int id)
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.EventosFiads.AsNoTracking().Include(e => e.IdPeriodoNavigation).FirstOrDefaultAsync(e => e.IdEvento == id);
    }

    public Task<Resultado> GuardarAsync(EventosFiad datos) => EscribirAsync(async db =>
    {
        var errores = new List<ErrorValidacion>();
        var nombre = datos.NombreEvento?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
            errores.Add(new("Nombre", "El nombre del evento está vacío", "Capture el nombre del evento"));
        else if (nombre.Length > 200)
            errores.Add(new("Nombre", "El nombre excede 200 caracteres", "Use un nombre más corto"));
        if (!CategoriasEvento.Todas.Contains(datos.CategoriaEvento))
            errores.Add(new("Categoría", "La categoría no es válida", "Elija Académico o Administrativo"));
        if (datos.FechaFin.Date < datos.FechaInicio.Date)
            errores.Add(new("Fecha", "La fecha de fin es anterior a la de inicio", "Elija una fecha de fin igual o posterior"));
        if (datos.HoraFin <= datos.HoraInicio)
            errores.Add(new("Hora", "La hora de fin debe ser posterior a la hora de inicio", "Corrija la hora de fin"));

        var periodo = await db.Periodos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == datos.IdPeriodo);
        if (periodo is null)
            errores.Add(new("Periodo", "No se ha seleccionado un periodo", "Elija el periodo activo"));
        if (errores.Count > 0) return Resultado.Falla(errores);

        var esNuevo = datos.IdEvento == 0;
        EventosFiad entidad;
        if (esNuevo)
        {
            entidad = new EventosFiad();
        }
        else
        {
            entidad = await db.EventosFiads.Include(e => e.IdPeriodoNavigation)
                .FirstOrDefaultAsync(e => e.IdEvento == datos.IdEvento) ?? throw new KeyNotFoundException();
            if (entidad.IdPeriodoNavigation.EstadoPeriodo == EstadosPeriodo.Finalizado)
                return PeriodoFinalizado("eventos");
        }

        // RF-14: se registra en el periodo activo; RF-15: no se edita en un periodo finalizado.
        if (periodo!.EstadoPeriodo == EstadosPeriodo.Finalizado)
            return PeriodoFinalizado("eventos");
        if ((esNuevo || entidad.IdPeriodo != periodo.Id) && periodo.EstadoPeriodo != EstadosPeriodo.Activo)
            return Resultado.Falla("Periodo", $"El periodo {periodo.CicloPeriodo} no está activo",
                "Registre el evento en el periodo activo o active primero este periodo");

        if (datos.FechaInicio.Date < periodo.FechaInicioPeriodo.Date || datos.FechaFin.Date > periodo.FechaFinalPeriodo.Date)
            return Resultado.Falla("Fecha",
                $"El evento queda fuera del periodo ({periodo.FechaInicioPeriodo:dd/MM/yyyy} a {periodo.FechaFinalPeriodo:dd/MM/yyyy})",
                "Elija fechas dentro del rango del periodo");

        entidad.IdPeriodo = periodo.Id;
        entidad.NombreEvento = nombre!;
        entidad.CategoriaEvento = datos.CategoriaEvento;
        entidad.FechaInicio = datos.FechaInicio.Date;
        entidad.FechaFin = datos.FechaFin.Date;
        entidad.HoraInicio = datos.HoraInicio;
        entidad.HoraFin = datos.HoraFin;
        if (esNuevo) db.EventosFiads.Add(entidad);
        await db.SaveChangesAsync();
        return Resultado.Ok(esNuevo ? "Evento registrado con éxito" : "Evento actualizado con éxito");
    });

    /// <summary>RF-16.</summary>
    public Task<Resultado> EliminarAsync(int id) => EscribirAsync(async db =>
    {
        var entidad = await db.EventosFiads.Include(e => e.IdPeriodoNavigation).FirstOrDefaultAsync(e => e.IdEvento == id);
        if (entidad is null)
            return Resultado.Falla("Evento", "El evento ya no existe", "Actualice el listado");
        if (entidad.IdPeriodoNavigation.EstadoPeriodo == EstadosPeriodo.Finalizado)
            return PeriodoFinalizado("eventos");

        db.EventosFiads.Remove(entidad);
        await db.SaveChangesAsync();
        return Resultado.Ok("Evento eliminado con éxito");
    });
}
