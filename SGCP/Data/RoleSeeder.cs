using Microsoft.AspNetCore.Identity;
using SGCP.Domain;

namespace SGCP.Data;

/// <summary>Crea los roles del SRS (Administrador, Docente, Estudiante, Auditor) si no existen.</summary>
public static class RoleSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var roleName in Roles.Todos)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}
