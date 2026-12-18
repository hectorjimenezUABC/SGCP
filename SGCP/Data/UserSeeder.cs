using Microsoft.AspNetCore.Identity;

namespace SGCP.Data;

/// <summary>
/// Crea usuarios de prueba, uno por rol. Sólo se ejecuta en Development (ver Program.cs) y toma
/// los correos y contraseñas de la sección "SeedUsers" de la configuración; nunca modifica
/// la contraseña de un usuario que ya existe.
/// </summary>
public static class UserSeeder
{
    public sealed class SeedUser
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
    }

    public static async Task SeedUsersAsync(IServiceProvider serviceProvider, IConfiguration configuration, ILogger logger)
    {
        var usuarios = configuration.GetSection("SeedUsers").Get<List<SeedUser>>() ?? [];
        if (usuarios.Count == 0) return;

        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var seed in usuarios.Where(u => !string.IsNullOrWhiteSpace(u.Email) && !string.IsNullOrWhiteSpace(u.Password)))
        {
            var user = await userManager.FindByEmailAsync(seed.Email);
            if (user is null)
            {
                user = new ApplicationUser { UserName = seed.Email, Email = seed.Email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, seed.Password);
                if (!result.Succeeded)
                {
                    logger.LogWarning("No se pudo crear el usuario de prueba {Email}: {Errores}", seed.Email,
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                    continue;
                }
            }

            if (!string.IsNullOrWhiteSpace(seed.Role) && !await userManager.IsInRoleAsync(user, seed.Role))
                await userManager.AddToRoleAsync(user, seed.Role);
        }
    }
}
