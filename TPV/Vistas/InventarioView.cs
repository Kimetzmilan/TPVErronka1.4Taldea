using TPV.Controladores;
using TPV.Modelos;

namespace TPV.Vistas;

public class InventarioView : UserControl
{
    private const double CantidadReposicion = 10;

    private readonly TpvControlador _controlador;
    private readonly FlowLayoutPanel _lista = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        Padding = new Padding(16)
    };
    private readonly Label _titulo;

    public InventarioView(TpvControlador controlador, Action alVolver)
    {
        _controlador = controlador;
        BackColor = Tema.Fondo;

        var barra = Tema.Barra("", out _titulo);
        barra.Controls.Add(Tema.BotonBarra("← Volver", (_, _) => alVolver()));

        Controls.Add(_lista);
        Controls.Add(barra);

        _lista.SizeChanged += (_, _) => Dibujar();
        Dibujar();
    }

    private void Dibujar()
    {
        _titulo.Text = $"Almacén ({_controlador.IngredientesConStockBajo} con stock bajo)";

        _lista.SuspendLayout();
        _lista.Controls.Clear();
        int ancho = Math.Max(300, _lista.ClientSize.Width - 40 - SystemInformation.VerticalScrollBarWidth);
        foreach (var ingrediente in _controlador.Ingredientes)
            _lista.Controls.Add(CrearFila(ingrediente, ancho));
        _lista.ResumeLayout();
    }

    private TableLayoutPanel CrearFila(Ingrediente ingrediente, int ancho)
    {
        var fila = new TableLayoutPanel
        {
            Width = ancho,
            Height = 64,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(12, 6, 12, 6),
            ColumnCount = 2,
            RowCount = 1
        };
        fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        string aviso = ingrediente.StockBajo ? " · ¡stock bajo!" : "";
        fila.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = Tema.Fuente(10.5f),
            ForeColor = ingrediente.StockBajo ? Tema.Error : Color.Black,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = $"{ingrediente.Nombre}\n{ingrediente.Stock.Cantidad()} {ingrediente.Unidad}{aviso}"
        }, 0, 0);

        var reponer = Tema.Boton($"Reponer +{CantidadReposicion}", relleno: false);
        reponer.Dock = DockStyle.Fill;
        reponer.Click += (_, _) =>
        {
            _controlador.Reponer(ingrediente, CantidadReposicion);
            Dibujar();
        };
        fila.Controls.Add(reponer, 1, 0);

        return fila;
    }
}
