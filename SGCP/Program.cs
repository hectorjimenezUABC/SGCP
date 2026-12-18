using Blazored.Toast;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using SGCP.Components;
using SGCP.Components.Account;
using SGCP.Data;
using SGCP.Models;
using SGCP.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.AddBlazoredToast();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Las cadenas de conexión se leen de variables de entorno (ConnectionStrings__DefaultConnection,
// ConnectionStrings__SgcpConnection) o de user-secrets; no se guardan en el repositorio.
static string Conexion(IConfiguration config, string nombre) =>
    config.GetConnectionString(nombre) is { Length: > 0 } valor
        ? valor
        : throw new InvalidOperationException(
            $"Falta la cadena de conexión '{nombre}'. Defínala con la variable de entorno ConnectionStrings__{nombre}.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(Conexion(builder.Configuration, "DefaultConnection")));

// Fábrica de contextos: cada operación usa su propio DbContext, como se recomienda para Blazor Server.
// AddDbContextFactory también registra SgcpDbContext como servicio scoped para las vistas de sólo lectura.
builder.Services.AddDbContextFactory<SgcpDbContext>(options =>
    options.UseSqlServer(Conexion(builder.Configuration, "SgcpConnection")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Password.RequiredLength = 8;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Capa de servicios con las reglas del SRS.
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
builder.Services.AddScoped<CalendarioService>();
builder.Services.AddScoped<PeriodoService>();
builder.Services.AddScoped<EventoService>();
builder.Services.AddScoped<DiaNoHabilService>();
builder.Services.AddScoped<AuditoriaService>();

// RNF-12: endpoint de salud para el monitoreo de disponibilidad.
builder.Services.AddHealthChecks()
    .AddDbContextCheck<SgcpDbContext>("sgcp-db")
    .AddDbContextCheck<ApplicationDbContext>("identity-db");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleSeeder.SeedRolesAsync(services);
    if (app.Environment.IsDevelopment())
        await UserSeeder.SeedUsersAsync(services, app.Configuration, app.Logger);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    // RNF-05: sólo HTTPS fuera de desarrollo.
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapHealthChecks("/health");
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.Run();
