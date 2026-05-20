namespace DigitalLibrary.Domain.Entities;

public class Libro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public int AnioPublicacion { get; set; }

    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public ICollection<LibroAutor> LibroAutores { get; set; } = new List<LibroAutor>();

    public ICollection<Ejemplar> Ejemplares { get; set; } = new List<Ejemplar>();
}