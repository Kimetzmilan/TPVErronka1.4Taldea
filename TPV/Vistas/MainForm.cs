using TPV.Controladores;
using TPV.Modelos;

namespace TPV.Vistas;

public class MainForm : Form
{
    private readonly TpvControlador _controlador = new();

    public MainForm()
    {
        Text = "TPV Restaurante";
        ClientSize = new Size(1100, 650);
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Fondo;
        AutoScaleMode = AutoScaleMode.Dpi;
        MostrarLogin();
    }

    private void Mostrar(Control pantalla)
    {
        SuspendLayout();
        foreach (Control anterior in Controls.Cast<Control>().ToList())
        {
            Controls.Remove(anterior);
            anterior.Dispose();
        }
        pantalla.Dock = DockStyle.Fill;
        Controls.Add(pantalla);
        ResumeLayout(true);
    }

    private void MostrarLogin() => Mostrar(new LoginView(_controlador, MostrarMesas));

    private void MostrarMesas() =>
        Mostrar(new MesasView(_controlador,
            alElegirMesa: MostrarComanda,
            alAbrirAlmacen: MostrarAlmacen,
            alCerrarSesion: () =>
            {
                _controlador.CerrarSesion();
                MostrarLogin();
            }));

    private void MostrarComanda(Mesa mesa)
    {
        var comanda = _controlador.AbrirComanda(mesa);
        Mostrar(new ComandaView(_controlador, comanda,
            alVolver: () =>
            {
                _controlador.CerrarComanda(comanda);
                MostrarMesas();
            },
            alCobrar: () =>
            {
                _controlador.Cobrar(comanda);
                MostrarMesas();
            }));
    }

    private void MostrarAlmacen() => Mostrar(new InventarioView(_controlador, MostrarMesas));
}
