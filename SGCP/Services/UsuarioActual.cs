using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using SGCP.Domain;

namespace SGCP.Services;

/// <summary>Datos del usuario que ejecuta la operación, para autorización y auditoría.</summary>
public interface IUsuarioActual
{
    Task<UsuarioInfo> ObtenerAsync();
}

public sealed record UsuarioInfo(string? Id, string? Nombre, bool EsAdministrador);

public sealed class UsuarioActual(AuthenticationStateProvider authState) : IUsuarioActual
{
    public async Task<UsuarioInfo> ObtenerAsync()
    {
        var user = (await authState.GetAuthenticationStateAsync()).User;
        if (user.Identity?.IsAuthenticated != true)
            return new UsuarioInfo(null, null, false);

        return new UsuarioInfo(
            user.FindFirstValue(ClaimTypes.NameIdentifier),
            user.Identity.Name,
            user.IsInRole(Roles.Administrador));
    }
}
