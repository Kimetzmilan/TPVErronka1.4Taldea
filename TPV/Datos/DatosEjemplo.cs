using TPV.Modelos;

namespace TPV.Datos;

public static class DatosEjemplo
{
    public static List<Ingrediente> Ingredientes() => new()
    {
        new Ingrediente(1, "Carne picada", 5, "kg", 1),
        new Ingrediente(2, "Pan de hamburguesa", 30, "ud", 6),
        new Ingrediente(3, "Patata", 10, "kg", 2),
        new Ingrediente(4, "Tomate", 6, "kg", 1),
        new Ingrediente(5, "Queso", 3, "kg", 0.5),
        new Ingrediente(6, "Masa de pizza", 15, "ud", 4),
        new Ingrediente(7, "Merluza", 4, "kg", 1),
        new Ingrediente(8, "Arroz", 5, "kg", 1),
        new Ingrediente(9, "Marisco", 2, "kg", 0.5),
        new Ingrediente(10, "Refresco de cola", 40, "ud", 10),
        new Ingrediente(11, "Agua", 40, "ud", 10),
        new Ingrediente(12, "Huevos", 30, "ud", 6)
    };

    public static List<Plato> Platos(List<Ingrediente> ingredientes)
    {
        IngredientePlato Usa(int id, double cantidad) =>
            new(ingredientes.First(i => i.Id == id), cantidad);

        return new List<Plato>
        {
            new(1, "Patatas fritas", "Ración de patatas", 4.5, "Entrantes",
                new() { Usa(3, 0.3) }),
            new(2, "Ensalada mixta", "Tomate, lechuga y atún", 6.5, "Entrantes",
                new() { Usa(4, 0.2) }),
            new(3, "Hamburguesa clásica", "Carne, queso y pan", 9.0, "Principales",
                new() { Usa(1, 0.2), Usa(2, 1), Usa(5, 0.03) }),
            new(4, "Pizza margarita", "Tomate y queso", 10.0, "Principales",
                new() { Usa(6, 1), Usa(4, 0.1), Usa(5, 0.15) }),
            new(5, "Paella de marisco", "Arroz con marisco", 14.5, "Principales",
                new() { Usa(8, 0.1), Usa(9, 0.15) }),
            new(6, "Merluza a la plancha", "Con patatas", 13.0, "Principales",
                new() { Usa(7, 0.25), Usa(3, 0.15) }),
            new(7, "Tarta de queso", "Casera", 5.5, "Postres",
                new() { Usa(5, 0.1), Usa(12, 2) }),
            new(8, "Refresco de cola", "Lata 33 cl", 2.5, "Bebidas",
                new() { Usa(10, 1) }),
            new(9, "Agua", "Botella 50 cl", 1.8, "Bebidas",
                new() { Usa(11, 1) })
        };
    }
}
