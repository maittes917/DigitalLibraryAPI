namespace DigitalLibrary.Domain.Entities;

public class Autor
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();
}