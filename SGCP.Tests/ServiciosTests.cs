using Microsoft.EntityFrameworkCore;
using SGCP.Domain;
using SGCP.Models;

namespace SGCP.Tests;

public class ServiciosTests : IDisposable
{
    private readonly BaseDePrueba _b = new();
    private static readonly DateTime Ene2027 = new(2027, 1, 4);
    private static readonly DateTime Ago2027 = new(2027, 8, 2);

    public void Dispose() => _b.Dispose();

    // ---------- Calendarios ----------

    [Fact]
    public async Task RF02_calendario_sin_estado_queda_inactivo()
    {
        var r = await _b.Calendarios.GuardarAsync(new CalendariosFiad { NombreCalendario = "C", Anio = 2030 });
        Assert.True(r.Exito);
        Assert.Equal("Calendario creado con éxito", r.Mensaje);
        using var db = _b.CreateDbContext();
        Assert.Equal(EstadosCalendario.Inactivo, db.CalendariosFiads.Single().EstadoCalendario);
    }

    [Fact]
    public async Task RF02_anio_repetido_es_rechazado()
    {
        await _b.CrearCalendarioAsync("A", 2027);
        var r = await _b.Calendarios.GuardarAsync(new CalendariosFiad { NombreCalendario = "B", Anio = 2027 });
        Assert.False(r.Exito);
        Assert.Contains(r.Errores, e => e.Campo == "Año");
    }

    [Fact]
    public async Task RNF03_solo_administrador_escribe()
    {
        _b.Usuario.EsAdministrador = false;
        var r = await _b.Calendarios.GuardarAsync(new CalendariosFiad { NombreCalendario = "C", Anio = 2030 });
        Assert.False(r.Exito);
        Assert.Contains(r.Errores, e => e.Campo == "Permisos");
    }

    [Fact]
    public async Task RF04_no_elimina_calendario_con_periodos()
    {
        var cal = await _b.CrearCalendarioAsync();
        await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027);
        var r = await _b.Calendarios.EliminarAsync(cal);
        Assert.False(r.Exito);
    }

    [Fact]
    public async Task RF03_no_edita_calendario_con_periodo_finalizado()
    {
        var cal = await _b.CrearCalendarioAsync();
        await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027, EstadosPeriodo.Activo);
        var p2 = await _b.CrearPeriodoAsync(cal, "2027-2", Ago2027);
        await _b.Periodos.ActivarAsync(p2); // 2027-1 queda Finalizado

        var c = await _b.Calendarios.ObtenerAsync(cal);
        c!.NombreCalendario = "Otro nombre";
        var r = await _b.Calendarios.GuardarAsync(c);
        Assert.False(r.Exito);
        Assert.Contains("cerrado", r.Errores[0].Motivo);
    }

    // ---------- Periodos ----------

    [Fact]
    public async Task RF01_periodo_sin_estado_queda_inactivo_y_nombre_es_unico()
    {
        var cal = await _b.CrearCalendarioAsync();
        await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027);
        Assert.Equal(EstadosPeriodo.Inactivo, (await _b.Periodos.ListarAsync()).Single().EstadoPeriodo);

        var r = await _b.Periodos.GuardarAsync(BaseDePrueba.Borrador(cal, "2027-1", Ago2027));
        Assert.False(r.Exito);
        Assert.Contains(r.Errores, e => e.Campo == "Ciclo");
    }

    [Fact]
    public async Task RF09_activar_finaliza_el_periodo_activo_anterior()
    {
        var cal = await _b.CrearCalendarioAsync();
        var p1 = await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027);
        var p2 = await _b.CrearPeriodoAsync(cal, "2027-2", Ago2027);

        Assert.Equal("Periodo activado con éxito", (await _b.Periodos.ActivarAsync(p1)).Mensaje);
        var r = await _b.Periodos.ActivarAsync(p2);
        Assert.True(r.Exito);

        Assert.Equal(EstadosPeriodo.Finalizado, (await _b.Periodos.ObtenerAsync(p1))!.EstadoPeriodo);
        Assert.Equal(EstadosPeriodo.Activo, (await _b.Periodos.ObtenerAsync(p2))!.EstadoPeriodo);
        Assert.False((await _b.Periodos.ActivarAsync(p2)).Exito); // ya activo
    }

    [Fact]
    public async Task RF06_RNF15_periodo_finalizado_no_se_modifica_ni_elimina()
    {
        var cal = await _b.CrearCalendarioAsync();
        var p1 = await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027, EstadosPeriodo.Finalizado);

        var b = BaseDePrueba.Borrador(cal, "2027-1-bis", Ene2027);
        b.Id = p1;
        Assert.False((await _b.Periodos.GuardarAsync(b)).Exito);
        Assert.False((await _b.Periodos.EliminarAsync(p1)).Exito);
        Assert.False((await _b.Periodos.ActivarAsync(p1)).Exito);
    }

    [Fact]
    public async Task RF07_no_elimina_periodo_con_dependencias()
    {
        var cal = await _b.CrearCalendarioAsync();
        var p = await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027, EstadosPeriodo.Activo);
        Assert.True((await _b.Dias.GuardarAsync(new DiasNoHabile { IdPeriodo = p, Fecha = Ene2027.AddDays(30), Motivo = "Asueto" })).Exito);

        var r = await _b.Periodos.EliminarAsync(p);
        Assert.False(r.Exito);
        Assert.Equal("Dependencias", r.Errores[0].Campo);
    }

    [Fact]
    public async Task Periodos_del_mismo_calendario_no_se_enciman()
    {
        var cal = await _b.CrearCalendarioAsync();
        await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027);
        var r = await _b.Periodos.GuardarAsync(BaseDePrueba.Borrador(cal, "2027-X", Ene2027.AddDays(30)));
        Assert.False(r.Exito);
        Assert.Contains(r.Errores, e => e.Motivo.Contains("encima"));
    }

    // ---------- Eventos y días no hábiles ----------

    [Fact]
    public async Task RF14_evento_requiere_periodo_activo_rango_y_horas()
    {
        var cal = await _b.CrearCalendarioAsync();
        var inactivo = await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027);
        var ev = new EventosFiad
        {
            IdPeriodo = inactivo, NombreEvento = "Semana de Ingeniería", CategoriaEvento = CategoriasEvento.Academico,
            FechaInicio = Ene2027.AddDays(40), FechaFin = Ene2027.AddDays(42),
            HoraInicio = new TimeOnly(9, 0), HoraFin = new TimeOnly(14, 0),
        };
        Assert.False((await _b.Eventos.GuardarAsync(ev)).Exito); // periodo no activo

        await _b.Periodos.ActivarAsync(inactivo);
        ev.HoraFin = new TimeOnly(8, 0);
        Assert.Contains((await _b.Eventos.GuardarAsync(ev)).Errores, e => e.Campo == "Hora");

        ev.HoraFin = new TimeOnly(14, 0);
        ev.FechaFin = Ene2027.AddDays(400);
        Assert.Contains((await _b.Eventos.GuardarAsync(ev)).Errores, e => e.Campo == "Fecha");

        ev.FechaFin = Ene2027.AddDays(42);
        var ok = await _b.Eventos.GuardarAsync(ev);
        Assert.True(ok.Exito);
        Assert.Equal("Evento registrado con éxito", ok.Mensaje);
    }

    [Fact]
    public async Task RF10_dia_no_habil_no_se_duplica_ni_sale_del_rango()
    {
        var cal = await _b.CrearCalendarioAsync();
        var p = await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027, EstadosPeriodo.Activo);
        var fecha = new DateTime(2027, 3, 15);

        Assert.True((await _b.Dias.GuardarAsync(new DiasNoHabile { IdPeriodo = p, Fecha = fecha, Motivo = "Natalicio de Benito Juárez" })).Exito);
        Assert.False((await _b.Dias.GuardarAsync(new DiasNoHabile { IdPeriodo = p, Fecha = fecha, Motivo = "Duplicado" })).Exito);
        Assert.False((await _b.Dias.GuardarAsync(new DiasNoHabile { IdPeriodo = p, Fecha = Ene2027.AddDays(-3), Motivo = "Fuera" })).Exito);
        Assert.False((await _b.Dias.GuardarAsync(new DiasNoHabile { IdPeriodo = p, Fecha = fecha.AddDays(1), Motivo = "  " })).Exito);
    }

    [Fact]
    public async Task RF11_RF13_registros_de_periodo_finalizado_son_de_solo_lectura()
    {
        var cal = await _b.CrearCalendarioAsync();
        var p1 = await _b.CrearPeriodoAsync(cal, "2027-1", Ene2027, EstadosPeriodo.Activo);
        await _b.Dias.GuardarAsync(new DiasNoHabile { IdPeriodo = p1, Fecha = new DateTime(2027, 3, 15), Motivo = "Asueto" });
        var p2 = await _b.CrearPeriodoAsync(cal, "2027-2", Ago2027);
        await _b.Periodos.ActivarAsync(p2);

        var dia = (await _b.Dias.ListarAsync(p1)).Single();
        dia.Motivo = "Cambio";
        Assert.False((await _b.Dias.GuardarAsync(dia)).Exito);
        Assert.False((await _b.Dias.EliminarAsync(dia.IdDiaNoHabil)).Exito);
    }

    // ---------- Auditoría ----------

    [Fact]
    public async Task RNF04_cada_escritura_queda_en_la_bitacora_con_usuario_y_valores()
    {
        var cal = await _b.CrearCalendarioAsync();
        var c = (await _b.Calendarios.ObtenerAsync(cal))!;
        c.NombreCalendario = "Renombrado";
        await _b.Calendarios.GuardarAsync(c);

        using var db = _b.CreateDbContext();
        var registros = await db.Auditoria.OrderBy(a => a.Id).ToListAsync();
        Assert.Equal(["Crear", "Modificar"], registros.Select(a => a.Operacion));
        Assert.All(registros, a => Assert.Equal("user-1", a.UsuarioId));
        var mod = registros[1];
        Assert.Contains("Calendario 2027", mod.ValoresAnteriores);
        Assert.Contains("Renombrado", mod.ValoresNuevos);
        Assert.DoesNotContain("Anio", mod.ValoresNuevos); // sólo campos modificados
    }
}
