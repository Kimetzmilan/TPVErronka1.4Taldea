namespace TPV.Modelos;

public record Plato(int Id, string Nombre, string Descripcion, double Precio, string Categoria,
                    List<IngredientePlato> Receta)
{
    public bool HayStock(int unidades) =>
        Receta.All(r => r.Ingrediente.Stock >= r.Cantidad * unidades);
}
