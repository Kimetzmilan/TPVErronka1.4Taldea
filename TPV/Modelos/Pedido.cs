namespace TPV.Modelos;

public enum EstadoCocina { Pendiente, Preparando, Listo }

public class LineaComanda(Plato plato, int cantidad)
{
    public Plato Plato { get; } = plato;
    public int Cantidad { get; set; } = cantidad;
    public EstadoCocina Estado { get; private set; } = EstadoCocina.Pendiente;

    public double Importe => Plato.Precio * Cantidad;

    public void SiguienteEstado() =>
        Estado = (EstadoCocina)(((int)Estado + 1) % Enum.GetValues<EstadoCocina>().Length);
}

public class Comanda(Mesa mesa, string hora, int comensales)
{
    public Mesa Mesa { get; } = mesa;
    public string Hora { get; } = hora;
    public int Comensales { get; } = comensales;
    public List<LineaComanda> Lineas { get; } = new();

    public double Total => Lineas.Sum(l => l.Importe);

    private LineaComanda Buscar(Plato plato) => Lineas.FirstOrDefault(l => l.Plato == plato);

    public int CantidadDe(Plato plato) => Buscar(plato)?.Cantidad ?? 0;

    public void Añadir(Plato plato)
    {
        var linea = Buscar(plato);
        if (linea != null) linea.Cantidad++;
        else Lineas.Add(new LineaComanda(plato, 1));
    }

    public void Quitar(Plato plato)
    {
        var linea = Buscar(plato);
        if (linea == null) return;
        if (linea.Cantidad > 1) linea.Cantidad--;
        else Lineas.Remove(linea);
    }

    public void Cobrar()
    {
        foreach (var linea in Lineas)
            foreach (var r in linea.Plato.Receta)
                r.Ingrediente.Descontar(r.Cantidad * linea.Cantidad);

        Mesa.Liberar();
    }
}
