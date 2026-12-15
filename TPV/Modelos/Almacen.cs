namespace TPV.Modelos;

public class Ingrediente(int id, string nombre, double stock, string unidad, double stockMinimo)
{
    public int Id { get; } = id;
    public string Nombre { get; } = nombre;
    public double Stock { get; private set; } = stock;
    public string Unidad { get; } = unidad;
    public double StockMinimo { get; } = stockMinimo;

    public bool StockBajo => Stock <= StockMinimo;

    public void Descontar(double cantidad) => Stock = Math.Max(0, Stock - cantidad);
    public void Reponer(double cantidad) => Stock += cantidad;
}

public record IngredientePlato(Ingrediente Ingrediente, double Cantidad);
