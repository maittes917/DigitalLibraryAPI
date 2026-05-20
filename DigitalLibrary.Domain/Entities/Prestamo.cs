namespace DigitalLibrary.Domain.Entities;

public class Prestamo
{
    public int Id { get; set; }

    public DateTime FechaPrestamo { get; set; }

    public DateTime FechaDevolucion { get; set; }

    public DateTime? FechaDevuelto { get; set; }

    public decimal Multa { get; set; }

    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public int EjemplarId { get; set; }

    public Ejemplar? Ejemplar { get; set; }
}