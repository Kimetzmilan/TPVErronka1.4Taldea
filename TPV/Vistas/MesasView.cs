using TPV.Controladores;
using TPV.Modelos;

namespace TPV.Vistas;

public class MesasView : UserControl
{
    public MesasView(TpvControlador controlador, Action<Mesa> alElegirMesa, Action alAbrirAlmacen, Action alCerrarSesion)
    {
        BackColor = Tema.Fondo;

        var cuadricula = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16) };
        foreach (var mesa in controlador.Mesas)
            cuadricula.Controls.Add(CrearTarjeta(controlador, mesa, alElegirMesa));

        var barra = Tema.Barra($"Sala · {controlador.Usuario?.Nombre}", out _);
        barra.Controls.Add(Tema.BotonBarra("Cerrar sesión", (_, _) => alCerrarSesion()));
        barra.Controls.Add(Tema.BotonBarra("Almacén", (_, _) => alAbrirAlmacen()));

        Controls.Add(cuadricula);
        Controls.Add(barra);
    }

    private static Button CrearTarjeta(TpvControlador controlador, Mesa mesa, Action<Mesa> alElegirMesa)
    {
        var tarjeta = new Button
        {
            Width = 200,
            Height = 130,
            Margin = new Padding(8),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.TopLeft,
            Padding = new Padding(8),
            Cursor = Cursors.Hand,
            Font = Tema.Fuente(11f),
            UseVisualStyleBackColor = false,
            BackColor = ColorDe(mesa.Estado),
            Text = $"Mesa {mesa.Id}\n{mesa.Plazas} plazas\n{mesa.Estado}\n{Detalle(controlador, mesa)}"
        };
        tarjeta.FlatAppearance.BorderSize = 0;
        tarjeta.Click += (_, _) => alElegirMesa(mesa);
        return tarjeta;
    }

    private static Color ColorDe(EstadoMesa estado) => estado switch
    {
        EstadoMesa.Libre => Tema.Libre,
        EstadoMesa.Ocupada => Tema.Ocupada,
        _ => Tema.Reservada
    };

    private static string Detalle(TpvControlador controlador, Mesa mesa)
    {
        var comanda = controlador.ComandaDe(mesa);
        if (comanda != null)
            return $"{comanda.Comensales} pers. · {comanda.Total.Euros()}";

        return mesa.Reserva == null ? "" : $"{mesa.Reserva.Cliente} · {mesa.Reserva.Hora}";
    }
}
