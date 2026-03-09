# Sistema de Gestión de Calendario de Períodos (SGCP)

## ?? Descripción

Sistema de gestión de calendario académico desarrollado con **Blazor .NET 9** y **MudBlazor**. Permite la administración completa de períodos académicos, eventos, días no hábiles y calendarios de la Facultad de Ingeniería, Arquitectura y Diseño (FIAD) de la UABC.

## ?? Tecnologías Utilizadas

- **Framework**: .NET 9 con Blazor Server
- **UI**: MudBlazor v8.15.0
- **ORM**: Entity Framework Core v9.0 (Database First)
- **Autenticación**: ASP.NET Core Identity
- **Base de Datos**: SQL Server (SGCP_DB)

## ? Características Principales

### Gestión de Entidades

- **Calendarios FIAD**: Crear y administrar múltiples calendarios académicos
- **Períodos**: Gestión completa de períodos escolares con todas sus fechas importantes:
  - Fechas de inicio y fin del período
  - Registro de Selección de Asignaturas (RSA)
  - Alta y Baja de materias (AD)
  - Período de clases
  - Encuadres
  - Exámenes ordinarios y extraordinarios
  - PAAD y RAAD
- **Eventos FIAD**: Registro de eventos académicos con fecha, horario y tipo
- **Días No Hábiles**: Control de días festivos y no hábiles por período

### Sistema de Roles

- **Administrador**: CRUD completo de todas las entidades
- **Consultor**: Acceso de solo lectura a calendarios y datos

### Interfaz de Usuario

- Diseño moderno y responsive con MudBlazor
- Tablas interactivas con búsqueda y filtrado
- Formularios intuitivos con validación
- Diálogos de confirmación
- Notificaciones toast (Snackbar)
- Vista de calendario unificada
- Navegación por drawer lateral

## ??? Estructura del Proyecto

```
SGCP/
??? Components/
?   ??? Account/          # Sistema de autenticación y gestión de cuenta
?   ??? Layout/           # Layouts principales (MainLayout)
?   ??? Pages/            # Páginas de la aplicación
?       ??? Home.razor
?       ??? Calendarios.razor / CalendarioForm.razor
?       ??? Periodos.razor / PeriodoForm.razor
?       ??? Eventos.razor / EventoForm.razor
?       ??? DiasNoHabiles.razor / DiasNoHablesForm.razor
?       ??? Calendario.razor (Vista unificada)
??? Data/
?   ??? ApplicationDbContext.cs
?   ??? ApplicationUser.cs
?   ??? RoleSeeder.cs
?   ??? UserSeeder.cs
??? Models/
?   ??? CalendariosFiad.cs
?   ??? Periodo.cs
?   ??? EventosFiad.cs
?   ??? DiasNoHabile.cs
?   ??? Convocatoria.cs
?   ??? SgcpDbContext.cs
??? Migrations/          # Migraciones de EF Core
??? Themes/              # Tema personalizado de MudBlazor
??? wwwroot/
    ??? app.css
    ??? images/
```

## ?? Instalación y Configuración

### Requisitos Previos

- .NET 9 SDK
- SQL Server (local o remoto)
- Visual Studio 2022 o VS Code

### Pasos de Instalación

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/hectorjimenezUABC/SGCP.git
   cd SGCP
   ```

2. **Configurar la cadena de conexión**
   
   Edita `appsettings.json` y actualiza la cadena de conexión:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=TU_SERVIDOR;Database=SGCP_DB;Trusted_Connection=True;TrustServerCertificate=True;",
       "SgcpDbConnection": "Server=TU_SERVIDOR;Database=SGCP_DB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. **Aplicar migraciones**
   ```bash
   cd SGCP
   dotnet ef database update
   dotnet ef database update --context SgcpDbContext
   ```

4. **Ejecutar el proyecto**
   ```bash
   dotnet run
   ```

5. **Acceder a la aplicación**
   
   Abre tu navegador en `https://localhost:5001`

## ?? Configuración Inicial de Usuarios

### Crear el primer usuario administrador

1. Registra un nuevo usuario en la aplicación
2. Ejecuta el siguiente SQL para asignar el rol de Administrador:

```sql
-- Obtener el ID del usuario
SELECT Id, Email FROM AspNetUsers WHERE Email = 'tu@email.com'

-- Obtener el ID del rol
SELECT Id, Name FROM AspNetRoles WHERE Name = 'Administrador'

-- Asignar el rol al usuario
INSERT INTO AspNetUserRoles (UserId, RoleId)
VALUES ('USER_ID_AQUI', 'ROLE_ID_AQUI')
```

## ?? Paquetes NuGet Principales

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="9.0.0" />
<PackageReference Include="MudBlazor" Version="8.15.0" />
```

## ??? Comandos Útiles

### Regenerar modelos desde la base de datos
```bash
dotnet ef dbcontext scaffold "Server=TU_SERVIDOR;Database=SGCP_DB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Models -c SgcpDbContext --force
```

### Crear nueva migración
```bash
dotnet ef migrations add NombreDeMigracion --context SgcpDbContext --output-dir Migrations/SgcpDb
```

### Compilar el proyecto
```bash
dotnet build
```

## ?? Capturas de Pantalla

*(Agrega capturas de pantalla de tu aplicación aquí)*

## ?? Seguridad

- Autenticación basada en ASP.NET Core Identity
- Autorización por roles (Administrador/Consultor)
- Protección de rutas sensibles
- Validación de formularios

## ?? Documentación Adicional

Para más información, consulta:
- [Documentación de MudBlazor](https://mudblazor.com/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [Blazor](https://learn.microsoft.com/aspnet/core/blazor/)

## ?? Contribuciones

Las contribuciones son bienvenidas. Por favor:

1. Haz un Fork del proyecto
2. Crea una rama para tu característica (`git checkout -b feature/AmazingFeature`)
3. Haz commit de tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## ?? Licencia

Este proyecto es de uso académico para la UABC - Facultad de Ingeniería, Arquitectura y Diseño.

## ????? Autor

**Héctor Jiménez**
- GitHub: [@hectorjimenezUABC](https://github.com/hectorjimenezUABC)

## ?? Contacto

Para preguntas o soporte, contacta a través de GitHub Issues.

---

? Si este proyecto te fue útil, considera darle una estrella en GitHub.
