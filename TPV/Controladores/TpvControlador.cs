using TPV.Datos;
using TPV.Modelos;

namespace TPV.Controladores;

public class TpvControlador
{
    private readonly Dictionary<Mesa, Comanda> _abiertas = new();

    public List<Mesa> Mesas { get; private set; } = new();
    public List<Ingrediente> Ingredientes { get; } = DatosEjemplo.Ingredientes();
    public List<Plato> Platos { get; }
    public Usuario Usuario { get; private set; }

    public int IngredientesConStockBajo => Ingredientes.Count(i => i.StockBajo);

    public TpvControlador()
    {
        Platos = DatosEjemplo.Platos(Ingredientes);
    }

    public async Task<string> IniciarSesionAsync(string contraseña)
    {
        var login = await ApiClient.LoginAsync(contraseña);
        if (login.Error != null) return login.Error;

        var mesas = await ApiClient.MesasAsync();
        if (mesas.Error != null) return mesas.Error;

        Usuario = login.Usuario;
        Mesas = mesas.Mesas;
        _abiertas.Clear();
        return null;
    }

    public void CerrarSesion() => Usuario = null;

    public Comanda ComandaDe(Mesa mesa) =>
        _abiertas.TryGetValue(mesa, out var comanda) ? comanda : null;

    public Comanda AbrirComanda(Mesa mesa)
    {
        var comanda = ComandaDe(mesa);
        if (comanda == null)
        {
            mesa.Ocupar();
            comanda = new Comanda(mesa, DateTime.Now.ToString("HH:mm"), comensales: 2);
            _abiertas[mesa] = comanda;
        }
        return comanda;
    }

    public void CerrarComanda(Comanda comanda)
    {
        if (comanda.Lineas.Count > 0) return;
        comanda.Mesa.Liberar();
        _abiertas.Remove(comanda.Mesa);
    }

    public void Cobrar(Comanda comanda)
    {
        comanda.Cobrar();
        _abiertas.Remove(comanda.Mesa);
    }

    public void AñadirPlato(Comanda comanda, Plato plato) => comanda.Añadir(plato);

    public void QuitarPlato(Comanda comanda, Plato plato) => comanda.Quitar(plato);

    public void AvanzarCocina(LineaComanda linea) => linea.SiguienteEstado();

    public void Reponer(Ingrediente ingrediente, double cantidad) => ingrediente.Reponer(cantidad);
}
