using Microsoft.EntityFrameworkCore;
using DigitalLibrary.Domain.Entities;

namespace DigitalLibrary.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Libro> Libros { get; set; }

    public DbSet<Autor> Autores { get; set; }

    public DbSet<Categoria> Categorias { get; set; }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Ejemplar> Ejemplares { get; set; }

    public DbSet<Prestamo> Prestamos { get; set; }

    public DbSet<Reserva> Reservas { get; set; }

    public DbSet<LibroAutor> LibroAutores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LibroAutor>()
            .HasKey(la => new { la.LibroId, la.AutorId });

        base.OnModelCreating(modelBuilder);
    }
}