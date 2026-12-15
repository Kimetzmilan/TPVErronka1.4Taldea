using TPV.Controladores;

namespace TPV.Vistas;

public class LoginView : UserControl
{
    private readonly TpvControlador _controlador;
    private readonly Action _alEntrar;
    private readonly Panel _caja = new() { Width = 360, Height = 260 };
    private readonly TextBox _txtContraseña = new() { UseSystemPasswordChar = true, Font = Tema.Fuente(12f), Dock = DockStyle.Top };
    private readonly Label _lblError = new() { ForeColor = Tema.Error, Dock = DockStyle.Top, Height = 44, Font = Tema.Fuente(9.5f) };
    private readonly Button _btnEntrar = Tema.Boton("Entrar");

    public LoginView(TpvControlador controlador, Action alEntrar)
    {
        _controlador = controlador;
        _alEntrar = alEntrar;
        BackColor = Tema.Fondo;

        var titulo = new Label
        {
            Text = "TPV Restaurante",
            Font = Tema.Fuente(24f, true),
            ForeColor = Tema.Primario,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 64
        };
        var etiqueta = new Label { Text = "Contraseña", Dock = DockStyle.Top, Height = 26, Font = Tema.Fuente(10f) };

        _btnEntrar.Dock = DockStyle.Top;
        _btnEntrar.Height = 44;
        _btnEntrar.Click += async (_, _) => await EntrarAsync();

        _txtContraseña.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await EntrarAsync();
        };
        _txtContraseña.TextChanged += (_, _) => _lblError.Text = "";

        _caja.Controls.Add(_btnEntrar);
        _caja.Controls.Add(_lblError);
        _caja.Controls.Add(_txtContraseña);
        _caja.Controls.Add(etiqueta);
        _caja.Controls.Add(titulo);
        Controls.Add(_caja);

        Resize += (_, _) => CentrarCaja();
        Load += (_, _) =>
        {
            CentrarCaja();
            _txtContraseña.Focus();
        };
    }

    private void CentrarCaja() =>
        _caja.Location = new Point((ClientSize.Width - _caja.Width) / 2, (ClientSize.Height - _caja.Height) / 2);

    private async Task EntrarAsync()
    {
        if (!_btnEntrar.Enabled) return;
        if (string.IsNullOrWhiteSpace(_txtContraseña.Text))
        {
            _lblError.Text = "Introduce la contraseña";
            return;
        }

        Bloquear(true);
        var error = await _controlador.IniciarSesionAsync(_txtContraseña.Text.Trim());

        if (error == null)
        {
            _alEntrar();
            return;
        }

        Bloquear(false);
        _lblError.Text = error;
        _txtContraseña.SelectAll();
        _txtContraseña.Focus();
    }

    private void Bloquear(bool bloqueado)
    {
        _btnEntrar.Enabled = !bloqueado;
        _txtContraseña.Enabled = !bloqueado;
        _btnEntrar.Text = bloqueado ? "Comprobando…" : "Entrar";
        if (bloqueado) _lblError.Text = "";
    }
}
