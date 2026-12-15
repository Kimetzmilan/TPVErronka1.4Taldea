using System.Globalization;

namespace TPV;

public static class Formato
{
    private static readonly CultureInfo Es = new("es-ES");

    public static string Euros(this double v) => v.ToString("N2", Es) + " €";
    public static string Cantidad(this double v) => v.ToString("N2", Es);
}
