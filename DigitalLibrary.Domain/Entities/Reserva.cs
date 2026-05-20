namespace DigitalLibrary.Domain.Entities;

public class Reserva
{
    public int Id { get; set; }

    public DateTime FechaReserva { get; set; }

    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public int LibroId { get; set; }

    public Libro? Libro { get; set; }
}