using TPV.Controladores;
using TPV.Modelos;

namespace TPV.Vistas;

public class ComandaView : UserControl
{
    private readonly TpvControlador _controlador;
    private readonly Comanda _comanda;
    private readonly List<string> _categorias;
    private string _categoriaActual;

    private readonly FlowLayoutPanel _panelCategorias = new() { Dock = DockStyle.Top, AutoSize = true, WrapContents = true };
    private readonly FlowLayoutPanel _panelPlatos = new() { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 8, 0, 0) };
    private readonly FlowLayoutPanel _panelTicket = new() { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    private readonly Label _lblTotal = new() { Dock = DockStyle.Top, Height = 44, Font = Tema.Fuente(16f, true), TextAlign = ContentAlignment.MiddleLeft };
    private readonly Button _btnCobrar = Tema.Boton("Cobrar");

    public ComandaView(TpvControlador controlador, Comanda comanda, Action alVolver, Action alCobrar)
    {
        _controlador = controlador;
        _comanda = comanda;
        _categorias = controlador.Platos.Select(p => p.Categoria).Distinct().ToList();
        _categoriaActual = _categorias.First();
        BackColor = Tema.Fondo;

        _btnCobrar.Dock = DockStyle.Top;
        _btnCobrar.Height = 48;
        _btnCobrar.Click += (_, _) => alCobrar();

        var barra = Tema.Barra($"Mesa {comanda.Mesa.Id} · {comanda.Comensales} comensales · {comanda.Hora}", out _);
        barra.Controls.Add(Tema.BotonBarra("← Volver", (_, _) => alVolver()));

        Controls.Add(CrearCuerpo());
        Controls.Add(barra);

        _panelTicket.SizeChanged += (_, _) => Dibujar();
        Dibujar();
    }

    private TableLayoutPanel CrearCuerpo()
    {
        var carta = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        carta.Controls.Add(_panelPlatos);
        carta.Controls.Add(_panelCategorias);

        var titulo = new Label { Text = "Comanda", Dock = DockStyle.Top, Height = 36, Font = Tema.Fuente(14f, true) };
        var pie = new Panel { Dock = DockStyle.Bottom, Height = 100 };
        pie.Controls.Add(_btnCobrar);
        pie.Controls.Add(_lblTotal);

        var ticket = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        ticket.Controls.Add(_panelTicket);
        ticket.Controls.Add(pie);
        ticket.Controls.Add(titulo);

        var cuerpo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        cuerpo.Controls.Add(carta, 0, 0);
        cuerpo.Controls.Add(ticket, 1, 0);
        return cuerpo;
    }

    private void Dibujar()
    {
        SuspendLayout();
        DibujarCategorias();
        DibujarPlatos();
        DibujarTicket();
        _lblTotal.Text = $"Total: {_comanda.Total.Euros()}";
        _btnCobrar.Enabled = _comanda.Lineas.Count > 0;
        ResumeLayout(true);
    }

    private void DibujarCategorias()
    {
        _panelCategorias.Controls.Clear();
        foreach (var categoria in _categorias)
        {
            var boton = Tema.Boton(categoria, relleno: categoria == _categoriaActual);
            boton.AutoSize = true;
            boton.Padding = new Padding(8, 2, 8, 2);
            boton.Click += (_, _) =>
            {
                _categoriaActual = categoria;
                Dibujar();
            };
            _panelCategorias.Controls.Add(boton);
        }
    }

    private void DibujarPlatos()
    {
        _panelPlatos.Controls.Clear();
        foreach (var plato in _controlador.Platos.Where(p => p.Categoria == _categoriaActual))
        {
            int enComanda = _comanda.CantidadDe(plato);
            bool hayStock = plato.HayStock(enComanda + 1);
            string extra = !hayStock ? "\nSin stock" : enComanda > 0 ? $"\nEn comanda: {enComanda}" : "";

            var boton = new Button
            {
                Width = 190,
                Height = 110,
                Margin = new Padding(0, 0, 10, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                UseVisualStyleBackColor = false,
                TextAlign = ContentAlignment.TopLeft,
                Font = Tema.Fuente(10f),
                Cursor = Cursors.Hand,
                Enabled = hayStock,
                Text = $"{plato.Nombre}\n{plato.Descripcion}\n{plato.Precio.Euros()}{extra}"
            };
            boton.FlatAppearance.BorderColor = hayStock ? Color.Silver : Tema.Error;
            boton.Click += (_, _) => Cambiar(() => _controlador.AñadirPlato(_comanda, plato));
            _panelPlatos.Controls.Add(boton);
        }
    }

    private void DibujarTicket()
    {
        _panelTicket.Controls.Clear();
        int ancho = Math.Max(260, _panelTicket.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
        foreach (var linea in _comanda.Lineas)
            _panelTicket.Controls.Add(CrearFilaTicket(linea, ancho));
    }

    private TableLayoutPanel CrearFilaTicket(LineaComanda linea, int ancho)
    {
        var fila = new TableLayoutPanel
        {
            Width = ancho,
            Height = 56,
            Margin = new Padding(0, 0, 0, 4),
            ColumnCount = 4,
            RowCount = 1
        };
        fila.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));
        fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
        fila.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));

        fila.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = Tema.Fuente(10f),
            Text = $"{linea.Cantidad} × {linea.Plato.Nombre}\n{linea.Importe.Euros()}"
        }, 0, 0);

        var estado = Tema.Boton(linea.Estado.ToString(), relleno: false);
        estado.Font = Tema.Fuente(8.5f);
        estado.Click += (_, _) => Cambiar(() => _controlador.AvanzarCocina(linea));
        fila.Controls.Add(estado, 1, 0);

        var menos = Tema.Boton("−", relleno: false);
        menos.Click += (_, _) => Cambiar(() => _controlador.QuitarPlato(_comanda, linea.Plato));
        fila.Controls.Add(menos, 2, 0);

        var mas = Tema.Boton("+", relleno: false);
        mas.Enabled = linea.Plato.HayStock(linea.Cantidad + 1);
        mas.Click += (_, _) => Cambiar(() => _controlador.AñadirPlato(_comanda, linea.Plato));
        fila.Controls.Add(mas, 3, 0);

        foreach (Control boton in new[] { estado, menos, mas })
            boton.Dock = DockStyle.Fill;

        return fila;
    }

    private void Cambiar(Action cambio)
    {
        cambio();
        Dibujar();
    }
}
