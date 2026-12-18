using SGCP.Domain;

namespace SGCP.Tests;

public class ReglasPeriodoTests
{
    private static readonly DateTime Inicio = new(2027, 1, 4);

    [Fact]
    public void Periodo_valido_no_tiene_errores()
        => Assert.Empty(ReglasPeriodo.Validar(BaseDePrueba.Borrador(1, "2027-1", Inicio)));

    [Fact]
    public void RF01_fin_anterior_al_inicio_es_error()
    {
        var b = BaseDePrueba.Borrador(1, "2027-1", Inicio);
        b.FechaFinalPeriodo = Inicio.AddDays(-1);
        Assert.Contains(ReglasPeriodo.Validar(b), e => e.Campo == "Periodo" && e.Motivo.Contains("anterior"));
    }

    [Fact]
    public void RF01_campos_vacios_son_error()
    {
        var errores = ReglasPeriodo.Validar(new PeriodoBorrador());
        Assert.Contains(errores, e => e.Campo == "Ciclo");
        Assert.Contains(errores, e => e.Campo == "Calendario");
        Assert.Contains(errores, e => e.Campo == "Clases" && e.Motivo.StartsWith("Falta"));
    }

    [Fact]
    public void Clases_fuera_del_periodo_es_error()
    {
        var b = BaseDePrueba.Borrador(1, "2027-1", Inicio);
        b.FechaFinalClases = b.FechaFinalPeriodo!.Value.AddDays(5);
        Assert.Contains(ReglasPeriodo.Validar(b), e => e.Campo == "Clases" && e.Motivo.Contains("fuera del periodo"));
    }

    [Fact]
    public void PAAD_debe_terminar_antes_de_clases()
    {
        var b = BaseDePrueba.Borrador(1, "2027-1", Inicio);
        b.FechaFinalPaad = b.FechaInicioClases!.Value.AddDays(1);
        Assert.Contains(ReglasPeriodo.Validar(b), e => e.Campo == "PAAD");
    }

    [Fact]
    public void Los_errores_incluyen_accion_correctiva()
    {
        var b = BaseDePrueba.Borrador(1, "2027-1", Inicio);
        b.FechaInicialOrdinarios = b.FechaInicioClases!.Value.AddDays(-1);
        Assert.All(ReglasPeriodo.Validar(b), e => Assert.False(string.IsNullOrWhiteSpace(e.Accion)));
    }
}
