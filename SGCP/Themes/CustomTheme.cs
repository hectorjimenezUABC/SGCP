using MudBlazor;

namespace SGCP.Themes;

public static class CustomTheme
{
    public static MudTheme Theme = new()
    {
        PaletteLight = new PaletteLight()
        {
            Primary = "#00753E", // Verde UABC
            Secondary = "#6B4DE6", // Morado
            Success = "#00753E",
            Info = "#2196F3",
            Warning = "#FFC107",
            Error = "#E53935",
            AppbarBackground = "#00753E",
            DrawerBackground = "#F5F5F5",
            DrawerText = "rgba(0,0,0, 0.87)",
            Background = "#FFFFFF"
        }
    };
}
