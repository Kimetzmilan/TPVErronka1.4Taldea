namespace TPV.Vistas;

public static class Tema
{
    public static readonly Color Primario = Color.FromArgb(0, 105, 92);
    public static readonly Color Fondo = Color.FromArgb(246, 251, 249);
    public static readonly Color Libre = Color.FromArgb(200, 230, 201);
    public static readonly Color Ocupada = Color.FromArgb(255, 218, 214);
    public static readonly Color Reservada = Color.FromArgb(239, 223, 214);
    public static readonly Color Error = Color.FromArgb(186, 26, 26);

    public static Font Fuente(float size, bool negrita = false) =>
        new("Segoe UI", size, negrita ? FontStyle.Bold : FontStyle.Regular);

    public static Button Boton(string texto, bool relleno = true)
    {
        var b = new Button
        {
            Text = texto,
            FlatStyle = FlatStyle.Flat,
            Font = Fuente(10f),
            Cursor = Cursors.Hand,
            BackColor = relleno ? Primario : Color.White,
            ForeColor = relleno ? Color.White : Primario,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderColor = Primario;
        return b;
    }

    public static Panel Barra(string titulo, out Label lblTitulo)
    {
        var barra = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Primario };
        lblTitulo = new Label
        {
            Dock = DockStyle.Fill,
            Text = titulo,
            ForeColor = Color.White,
            Font = Fuente(14f, true),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0)
        };
        barra.Controls.Add(lblTitulo);
        return barra;
    }

    public static Button BotonBarra(string texto, EventHandler onClick)
    {
        var b = Boton(texto, relleno: false);
        b.Dock = DockStyle.Right;
        b.Width = 130;
        b.Margin = new Padding(8);
        b.Click += onClick;
        return b;
    }
}
