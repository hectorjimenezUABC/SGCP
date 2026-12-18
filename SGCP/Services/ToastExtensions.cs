using Blazored.Toast.Services;
using SGCP.Domain;

namespace SGCP.Services;

public static class ToastExtensions
{
    /// <summary>Muestra el mensaje de éxito o cada error con campo, motivo y acción (RNF-10).</summary>
    public static void Mostrar(this IToastService toast, Resultado r)
    {
        if (r.Exito)
        {
            toast.ShowSuccess(r.Mensaje ?? "Operación realizada con éxito");
            return;
        }
        foreach (var e in r.Errores)
            toast.ShowError(e.ToString());
    }
}
