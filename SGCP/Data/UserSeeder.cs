using Microsoft.AspNetCore.Identity;
using SGCP.Data;

namespace SGCP.Data;

public static class UserSeeder
{
    public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
    {
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Asegurar que los roles existen
        string[] roleNames = { "Administrador", "Consultor" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Crear usuario Administrador
        var adminEmail = "admin@sgcp.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true // Confirmamos el email automáticamente para desarrollo
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!"); // Cambiar contraseña en producción
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Administrador");
            }
        }

        // Crear usuario Administrador alternativo (Gmail)
        var adminGmailEmail = "admin@gmail.com";
        var adminGmailUser = await userManager.FindByEmailAsync(adminGmailEmail);
        
        if (adminGmailUser == null)
        {
            adminGmailUser = new ApplicationUser
            {
                UserName = adminGmailEmail,
                Email = adminGmailEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminGmailUser, "Admin123!");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminGmailUser, "Administrador");
            }
        }
        else
        {
            // Si existe, actualizar contraseña y asegurar que tiene el rol
            var token = await userManager.GeneratePasswordResetTokenAsync(adminGmailUser);
            await userManager.ResetPasswordAsync(adminGmailUser, token, "Admin123!");
            
            if (!await userManager.IsInRoleAsync(adminGmailUser, "Administrador"))
            {
                await userManager.AddToRoleAsync(adminGmailUser, "Administrador");
            }
        }

        // Crear usuario Estudiante
        var estudianteEmail = "estudiante@sgcp.com";
        var estudianteUser = await userManager.FindByEmailAsync(estudianteEmail);
        
        if (estudianteUser == null)
        {
            estudianteUser = new ApplicationUser
            {
                UserName = estudianteEmail,
                Email = estudianteEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(estudianteUser, "Estudiante123!");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(estudianteUser, "Estudiante");
            }
        }
    }
}
