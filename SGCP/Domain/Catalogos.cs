namespace SGCP.Domain;

/// <summary>Estados posibles de un periodo escolar (SRS RF-01, RF-06, RF-09).</summary>
public static class EstadosPeriodo
{
    public const string Inactivo = "Inactivo";
    public const string Activo = "Activo";
    public const string Finalizado = "Finalizado";

    public static readonly string[] Todos = [Inactivo, Activo, Finalizado];
}

/// <summary>Estados posibles de un calendario FIAD (SRS RF-02).</summary>
public static class EstadosCalendario
{
    public const string Inactivo = "Inactivo";
    public const string Activo = "Activo";

    public static readonly string[] Todos = [Inactivo, Activo];
}

/// <summary>Roles del sistema (SRS 2.3 y RNF-03). Sólo Administrador escribe.</summary>
public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Docente = "Docente";
    public const string Estudiante = "Estudiante";
    public const string Auditor = "Auditor";

    public static readonly string[] Todos = [Administrador, Docente, Estudiante, Auditor];

    /// <summary>Roles con acceso a la bitácora de auditoría.</summary>
    public const string ConsultaAuditoria = Administrador + "," + Auditor;
}

/// <summary>Categorías de evento FIAD.</summary>
public static class CategoriasEvento
{
    public const string Academico = "Académico";
    public const string Administrativo = "Administrativo";

    public static readonly string[] Todas = [Academico, Administrativo];
}
