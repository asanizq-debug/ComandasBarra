using System.Globalization;

namespace ComandasBarra;

// Para escribir los importes siempre igual: 1,50 €
public static class Formato
{
    public static string Euros(decimal importe) =>
        importe.ToString("C", CultureInfo.GetCultureInfo("es-ES"));
}
