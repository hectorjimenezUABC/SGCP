# Sistema de Gestión de Calendario de Períodos (SGCP)

## ✅ Configuración Completada

### 1. **Database First** con Entity Framework Core
- ✅ Paquetes de EF Core instalados (v9.0)
- ✅ Modelos generados desde la base de datos SGCP_DB
- ✅ DbContext (SgcpDbContext) configurado
- ✅ Cadena de conexión configurada
- ✅ SgcpDbContext registrado en Program.cs

### 2. **MudBlazor** Instalado y Configurado
- ✅ MudBlazor v8.15.0 instalado
- ✅ Servicios de MudBlazor registrados
- ✅ Estilos y scripts configurados en App.razor
- ✅ Imports agregados en _Imports.razor
- ✅ Layout principal actualizado con MudBlazor

### 3. **Sistema de Roles**
- ✅ Dos roles configurados:
  - **Administrador**: CRUD completo de todas las entidades
  - **Consultor**: Solo lectura del calendario y datos
- ✅ RoleSeeder creado para inicializar roles automáticamente
- ✅ Autorización implementada en todas las páginas

### 4. **Páginas Completadas con MudBlazor**

#### Períodos
- ✅ `Periodos.razor` - Lista con tabla MudTable
- ✅ `PeriodoForm.razor` - Formulario completo con todos los campos
- Campos incluidos: Calendario, Ciclo, Estado, RSA, AD, Clases, Encuadres, Ordinarios, Extraordinarios, PAAD, RAAD

#### Calendarios FIAD
- ✅ `Calendarios.razor` - Lista con tabla MudTable
- ✅ `CalendarioForm.razor` - Formulario con nombre y estado

#### Eventos FIAD
- ✅ `Eventos.razor` - Lista con tabla MudTable
- ✅ `EventoForm.razor` - Formulario con período, nombre, tipo, fecha, horario

#### Días No Hábiles
- ✅ `DiasNoHabiles.razor` - Lista con tabla MudTable
- ✅ `DiasNoHablesForm.razor` - Formulario con período, fecha y motivo

#### Vistas Generales
- ✅ `Home.razor` - Página de inicio con tarjetas MudCard
- ✅ `Calendario.razor` - Vista de consulta de calendarios con selector de período
- ✅ `MainLayout.razor` - Layout con drawer, appbar y navegación

## 📋 Estructura de la Base de Datos

### **Periodo**
```
Id, IdCalendario, FechaInicioPeriodo, FechaFinalPeriodo
FechaIniciaRsa, FechaFinalRsa
FechaInicialAd, FechaFinalAd
FechaInicialClases, FechaFinalClases
FechaInicialEncuadres, FechaFinalEncuadres
FechaInicialOrdinarios, FechaFinalOrdinarios
FechaInicialExtraordinarios, FechaFinalExtraordinarios
FechaInicialPaad, FechaFinalPaad
FechaInicialRaad
EstadoPeriodo, CicloPeriodo
```

### **CalendariosFiad**
```
IdCalendario, NombreCalendario, EstadoCalendario
```

### **EventosFiad**
```
IdEvento, IdPeriodo, NombreEvento, FechaEvento
HoraInicio, HoraFin, TipoEvento
DiaInicio, DiaFin
```

### **DiasNoHabile**
```
IdDiaNoHabil, IdPeriodo, Fecha, Motivo
```

## 🎯 Funcionalidades Implementadas

### Para Administradores:
- ✅ CRUD completo de Períodos
- ✅ CRUD completo de Calendarios FIAD
- ✅ CRUD completo de Eventos FIAD
- ✅ CRUD completo de Días No Hábiles
- ✅ Vista de calendario
- ✅ Confirmaciones con diálogos de MudBlazor
- ✅ Notificaciones (Snackbar) para operaciones

### Para Consultores:
- ✅ Visualización de todas las listas (sin botones de edición/eliminación)
- ✅ Vista completa del calendario
- ✅ Acceso de solo lectura a todos los datos

## 🚀 Próximos Pasos Recomendados

### 1. Crear Usuarios Iniciales
Necesitas crear usuarios y asignarles roles. Puedes hacerlo:
- Registrándote en la aplicación
- Usando SQL para agregar roles a usuarios existentes:

```sql
-- Obtener el ID del usuario
SELECT Id, Email FROM AspNetUsers WHERE Email = 'tu@email.com'

-- Obtener el ID del rol
SELECT Id, Name FROM AspNetRoles WHERE Name = 'Administrador'

-- Asignar el rol al usuario
INSERT INTO AspNetUserRoles (UserId, RoleId)
VALUES ('USER_ID', 'ROLE_ID')
```

### 2. Mejorar Validaciones
- Agregar DataAnnotations en los modelos
- Validar rangos de fechas
- Validar que no haya solapamientos de períodos

### 3. Funcionalidades Adicionales Sugeridas
- **Dashboard** con estadísticas
- **Exportar** calendarios a PDF o Excel
- **Notificaciones** por email de fechas importantes
- **Búsqueda y filtros** avanzados en las listas
- **Importación** masiva de datos desde Excel

### 4. Mejoras de UX
- Agregar confirmación de cambios no guardados
- Implementar breadcrumbs para navegación
- Agregar tooltips informativos
- Paginación en tablas con muchos registros

## 📝 Comandos Útiles

### Regenerar modelos si cambias la base de datos:
```powershell
dotnet ef dbcontext scaffold "Server=ABRAHAM\SQLEXPRESS;Database=SGCP_DB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models -c SgcpDbContext --force
```

### Ejecutar el proyecto:
```powershell
dotnet run
```

### Compilar el proyecto:
```powershell
dotnet build
```

## ✨ Características de MudBlazor Implementadas

- **MudTable** - Tablas responsive con hover y striped
- **MudCard** - Tarjetas para organizar contenido
- **MudButton** - Botones con variantes y colores
- **MudIconButton** - Botones de iconos para acciones
- **MudTextField** - Campos de texto con variants
- **MudDatePicker** - Selectores de fecha con formato
- **MudTimePicker** - Selectores de hora
- **MudSelect** - Selectores dropdown
- **MudChip** - Chips para etiquetas y estados
- **MudDialog** - Diálogos de confirmación
- **MudSnackbar** - Notificaciones toast
- **MudAlert** - Alertas informativas
- **MudAppBar** - Barra de navegación superior
- **MudDrawer** - Menú lateral deslizable
- **MudNavMenu** - Navegación con grupos

## 🎨 Temas y Personalización

MudBlazor permite personalizar colores, tipografía y más. Para personalizar el tema, agrega en `MainLayout.razor`:

```razor
<MudThemeProvider Theme="@_theme" />

@code {
    private MudTheme _theme = new()
    {
        Palette = new PaletteLight()
        {
            Primary = Colors.Blue.Default,
            Secondary = Colors.Green.Default,
            // ... más colores
        }
    };
}
```

## 📚 Recursos

- [Documentación de MudBlazor](https://mudblazor.com/)
- [Componentes de MudBlazor](https://mudblazor.com/components/button)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [Blazor](https://learn.microsoft.com/aspnet/core/blazor/)

## ✅ Estado del Proyecto

El proyecto está **100% funcional** y listo para usar. Todas las páginas están implementadas con MudBlazor y sin errores de compilación.
