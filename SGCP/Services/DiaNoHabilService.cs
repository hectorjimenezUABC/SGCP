using Microsoft.EntityFrameworkCore;
using SGCP.Domain;
using SGCP.Models;

namespace SGCP.Services;

/// <summary>Días no hábiles de un periodo (SRS RF-10 a RF-13).</summary>
public class DiaNoHabilService(IDbContextFactory<SgcpDbContext> factory, IUsuarioActual usuario, ILogger<DiaNoHabilService> logger)
    : ServicioBase(factory, usuario, logger)
{
    public async Task<List<DiasNoHabile>> ListarAsync(int? idPeriodo = null)
    {
        await using var db = await Factory.CreateDbContextAsync();
        var q = db.DiasNoHabiles.AsNoTracking().Include(d => d.IdPeriodoNavigation).AsQueryable();
        if (idPeriodo is not null) q = q.Where(d => d.IdPeriodo == idPeriodo);
        return await q.OrderBy(d => d.Fecha).ToListAsync();
    }

    public async Task<DiasNoHabile?> ObtenerAsync(int id)
    {
        await using var db = await Factory.CreateDbContextAsync();
        return await db.DiasNoHabiles.AsNoTracking().Include(d => d.IdPeriodoNavigation).FirstOrDefaultAsync(d => d.IdDiaNoHabil == id);
    }

    public Task<Resultado> GuardarAsync(DiasNoHabile datos) => EscribirAsync(async db =>
    {
        var motivo = datos.Motivo?.Trim();
        var errores = new List<ErrorValidacion>();
        if (string.IsNullOrWhiteSpace(motivo))
            errores.Add(new("Motivo", "El motivo está vacío", "Capture el motivo de la suspensión"));
        else if (motivo.Length > 200)
            errores.Add(new("Motivo", "El motivo excede 200 caracteres", "Resuma el motivo"));
        if (datos.Fecha == default)
            errores.Add(new("Fecha", "No se ha seleccionado la fecha", "Seleccione la fecha en el calendario"));

        var periodo = await db.Periodos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == datos.IdPeriodo);
        if (periodo is null)
            errores.Add(new("Periodo", "No se ha seleccionado un periodo", "Elija el periodo activo"));
        if (errores.Count > 0) return Resultado.Falla(errores);

        var esNuevo = datos.IdDiaNoHabil == 0;
        DiasNoHabile entidad;
        if (esNuevo)
        {
            entidad = new DiasNoHabile();
        }
        else
        {
            entidad = await db.DiasNoHabiles.Include(d => d.IdPeriodoNavigation)
                .FirstOrDefaultAsync(d => d.IdDiaNoHabil == datos.IdDiaNoHabil) ?? throw new KeyNotFoundException();
            if (entidad.IdPeriodoNavigation.EstadoPeriodo == EstadosPeriodo.Finalizado)
                return PeriodoFinalizado("días no hábiles");
        }

        if (periodo!.EstadoPeriodo == EstadosPeriodo.Finalizado)
            return PeriodoFinalizado("días no hábiles");
        if ((esNuevo || entidad.IdPeriodo != periodo.Id) && periodo.EstadoPeriodo != EstadosPeriodo.Activo)
            return Resultado.Falla("Periodo", $"El periodo {periodo.CicloPeriodo} no está activo",
                "Registre el día no hábil en el periodo activo o active primero este periodo");

        var fecha = datos.Fecha.Date;
        if (fecha < periodo.FechaInicioPeriodo.Date || fecha > periodo.FechaFinalPeriodo.Date)
            return Resultado.Falla("Fecha",
                $"La fecha está fuera del periodo ({periodo.FechaInicioPeriodo:dd/MM/yyyy} a {periodo.FechaFinalPeriodo:dd/MM/yyyy})",
                "Elija una fecha dentro del rango del periodo");
        if (await db.DiasNoHabiles.AnyAsync(d => d.IdPeriodo == periodo.Id && d.Fecha == fecha && d.IdDiaNoHabil != datos.IdDiaNoHabil))
            return Resultado.Falla("Fecha", $"El {fecha:dd/MM/yyyy} ya se encuentra registrado como día no hábil",
                "Elija otra fecha o edite el registro existente");

        entidad.IdPeriodo = periodo.Id;
        entidad.Fecha = fecha;
        entidad.Motivo = motivo!;
        if (esNuevo) db.DiasNoHabiles.Add(entidad);
        await db.SaveChangesAsync();
        return Resultado.Ok(esNuevo ? "Día no hábil registrado con éxito" : "Día no hábil actualizado con éxito");
    });

    /// <summary>RF-13.</summary>
    public Task<Resultado> EliminarAsync(int id) => EscribirAsync(async db =>
    {
        var entidad = await db.DiasNoHabiles.Include(d => d.IdPeriodoNavigation).FirstOrDefaultAsync(d => d.IdDiaNoHabil == id);
        if (entidad is null)
            return Resultado.Falla("Día no hábil", "El registro ya no existe", "Actualice el listado");
        if (entidad.IdPeriodoNavigation.EstadoPeriodo == EstadosPeriodo.Finalizado)
            return PeriodoFinalizado("días no hábiles");

        db.DiasNoHabiles.Remove(entidad);
        await db.SaveChangesAsync();
        return Resultado.Ok("Día no hábil eliminado con éxito");
    });
}
