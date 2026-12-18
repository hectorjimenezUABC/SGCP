using Microsoft.EntityFrameworkCore;
using SGCP.Domain;
using SGCP.Models;

namespace SGCP.Services;

/// <summary>Ciclo de vida de los periodos escolares (SRS RF-01, RF-06 a RF-09, RNF-14, RNF-15).</summary>
public class PeriodoService(IDbContextFactory<SgcpDbContext> factory, IUsuarioActual usuario, ILogger<PeriodoService> logger)
    : ServicioBase(factory, usuario, logger)
{
    /// <summary>RF-08: listado ordenado por fecha de inicio descendente.</summary>
    public async Task<List<Periodo>> ListarAsync()
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.Periodos.AsNoTracking()
            .Include(p => p.IdCalendarioNavigation)
            .OrderByDescending(p => p.FechaInicioPeriodo)
            .ToListAsync();
    }

    public async Task<Periodo?> ObtenerAsync(int id)
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.Periodos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Periodo?> ObtenerActivoAsync()
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.Periodos.AsNoTracking().FirstOrDefaultAsync(p => p.EstadoPeriodo == EstadosPeriodo.Activo);
    }

    public Task<Resultado> GuardarAsync(PeriodoBorrador borrador) => EscribirAsync(async db =>
    {
        var errores = ReglasPeriodo.Validar(borrador);
        if (errores.Count > 0) return Resultado.Falla(errores);

        var esNuevo = borrador.Id == 0;
        var estadoNuevo = string.IsNullOrWhiteSpace(borrador.EstadoPeriodo) ? EstadosPeriodo.Inactivo : borrador.EstadoPeriodo;
        Periodo entidad;
        string? estadoAnterior = null;

        if (esNuevo)
        {
            entidad = new Periodo();
        }
        else
        {
            entidad = await db.Periodos.FirstOrDefaultAsync(p => p.Id == borrador.Id) ?? throw new KeyNotFoundException();
            estadoAnterior = entidad.EstadoPeriodo;
            if (estadoAnterior == EstadosPeriodo.Finalizado)
                return Resultado.Falla("Estado", "El periodo está finalizado y no puede ser modificado",
                    "Los periodos finalizados son de sólo lectura");
        }

        var ciclo = borrador.CicloPeriodo!.Trim();
        if (await db.Periodos.AnyAsync(p => p.CicloPeriodo == ciclo && p.Id != borrador.Id))
            errores.Add(new("Ciclo", $"Ya existe un periodo con el nombre {ciclo}", "Use un nombre de periodo distinto"));
        if (!await db.CalendariosFiads.AnyAsync(c => c.IdCalendario == borrador.IdCalendario))
            errores.Add(new("Calendario", "El calendario seleccionado no existe", "Elija un calendario del listado"));

        var traslape = await db.Periodos
            .Where(p => p.IdCalendario == borrador.IdCalendario && p.Id != borrador.Id
                        && borrador.FechaInicioPeriodo <= p.FechaFinalPeriodo
                        && borrador.FechaFinalPeriodo >= p.FechaInicioPeriodo)
            .Select(p => new { p.CicloPeriodo, p.FechaInicioPeriodo, p.FechaFinalPeriodo })
            .FirstOrDefaultAsync();
        if (traslape is not null)
            errores.Add(new("Periodo",
                $"Se encima con el periodo {traslape.CicloPeriodo} ({traslape.FechaInicioPeriodo:dd/MM/yyyy} a {traslape.FechaFinalPeriodo:dd/MM/yyyy})",
                $"Inicie el periodo después del {traslape.FechaFinalPeriodo:dd/MM/yyyy} o termínelo antes del {traslape.FechaInicioPeriodo:dd/MM/yyyy}"));

        if (!esNuevo && estadoNuevo != EstadosPeriodo.Finalizado)
        {
            // Los eventos y días no hábiles deben seguir cayendo dentro del periodo.
            var fueraEventos = await db.EventosFiads.CountAsync(e => e.IdPeriodo == entidad.Id
                && (e.FechaInicio < borrador.FechaInicioPeriodo || e.FechaFin > borrador.FechaFinalPeriodo));
            var fueraDias = await db.DiasNoHabiles.CountAsync(d => d.IdPeriodo == entidad.Id
                && (d.Fecha < borrador.FechaInicioPeriodo || d.Fecha > borrador.FechaFinalPeriodo));
            if (fueraEventos + fueraDias > 0)
                errores.Add(new("Periodo",
                    $"Con las nuevas fechas quedarían fuera {fueraEventos} evento(s) y {fueraDias} día(s) no hábil(es)",
                    "Ajuste o elimine esos registros antes de acortar el periodo"));
        }
        if (errores.Count > 0) return Resultado.Falla(errores);

        await using var tx = await db.Database.BeginTransactionAsync();
        if (estadoNuevo == EstadosPeriodo.Activo && estadoAnterior != EstadosPeriodo.Activo)
            await FinalizarActivoAnteriorAsync(db, entidad.Id);

        borrador.AplicarA(entidad);
        entidad.EstadoPeriodo = estadoNuevo;
        if (esNuevo) db.Periodos.Add(entidad);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return Resultado.Ok(esNuevo ? "Periodo creado con éxito" : "Periodo actualizado con éxito");
    });

    /// <summary>RF-09: activa el periodo y finaliza el que estaba activo.</summary>
    public Task<Resultado> ActivarAsync(int id) => EscribirAsync(async db =>
    {
        var entidad = await db.Periodos.FirstOrDefaultAsync(p => p.Id == id);
        if (entidad is null)
            return Resultado.Falla("Periodo", "El periodo ya no existe", "Actualice el listado");
        if (entidad.EstadoPeriodo == EstadosPeriodo.Activo)
            return Resultado.Falla("Estado", "El periodo ya se encuentra activo", "No es necesario activarlo de nuevo");
        if (entidad.EstadoPeriodo == EstadosPeriodo.Finalizado)
            return Resultado.Falla("Estado", "El periodo está finalizado y no puede reactivarse",
                "Los periodos finalizados son de sólo lectura");

        await using var tx = await db.Database.BeginTransactionAsync();
        var anterior = await FinalizarActivoAnteriorAsync(db, entidad.Id);
        entidad.EstadoPeriodo = EstadosPeriodo.Activo;
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        return Resultado.Ok(anterior is null
            ? "Periodo activado con éxito"
            : $"Periodo activado con éxito; el periodo {anterior} quedó Finalizado");
    });

    /// <summary>RF-07 y RNF-14: no elimina periodos finalizados ni con eventos o días no hábiles.</summary>
    public Task<Resultado> EliminarAsync(int id) => EscribirAsync(async db =>
    {
        var entidad = await db.Periodos.FirstOrDefaultAsync(p => p.Id == id);
        if (entidad is null)
            return Resultado.Falla("Periodo", "El periodo ya no existe", "Actualice el listado");
        if (entidad.EstadoPeriodo == EstadosPeriodo.Finalizado)
            return Resultado.Falla("Estado", "El periodo está finalizado y no puede eliminarse",
                "Los periodos finalizados forman parte del historial inmutable");

        var eventos = await db.EventosFiads.CountAsync(e => e.IdPeriodo == id);
        var dias = await db.DiasNoHabiles.CountAsync(d => d.IdPeriodo == id);
        if (eventos + dias > 0)
            return Resultado.Falla("Dependencias",
                $"El periodo tiene {eventos} evento(s) y {dias} día(s) no hábil(es) asociados",
                "Elimine primero esos registros");

        db.Periodos.Remove(entidad);
        await db.SaveChangesAsync();
        return Resultado.Ok("Periodo eliminado con éxito");
    });

    private static async Task<string?> FinalizarActivoAnteriorAsync(SgcpDbContext db, int idExcluido)
    {
        var activo = await db.Periodos.FirstOrDefaultAsync(p => p.EstadoPeriodo == EstadosPeriodo.Activo && p.Id != idExcluido);
        if (activo is null) return null;
        activo.EstadoPeriodo = EstadosPeriodo.Finalizado;
        // Se guarda antes para no violar el índice único de periodo activo.
        await db.SaveChangesAsync();
        return activo.CicloPeriodo;
    }
}
