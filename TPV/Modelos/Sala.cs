namespace TPV.Modelos;

public enum EstadoMesa { Libre, Ocupada, Reservada }

public record Reserva(string Cliente, string Hora, int Personas);

public record Usuario(int Id, string Nombre, string Rol);

public class Mesa(int id, int plazas, EstadoMesa estado = EstadoMesa.Libre, Reserva reserva = null)
{
    public int Id { get; } = id;
    public int Plazas { get; } = plazas;
    public Reserva Reserva { get; } = reserva;
    public EstadoMesa Estado { get; private set; } = estado;

    public void Ocupar() => Estado = EstadoMesa.Ocupada;
    public void Liberar() => Estado = EstadoMesa.Libre;
}
