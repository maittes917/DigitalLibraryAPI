using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalLibrary.Infrastructure.Persistence;
using DigitalLibrary.Domain.Entities;

namespace DigitalLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    private readonly AppDbContext _context;

    public LibrosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Libros
    [HttpGet]
    public async Task<IActionResult> ObtenerLibros()
    {
        var libros = await _context.Libros.ToListAsync();
        return Ok(libros);
    }

    // ✅ POST (solo UNO)
    [HttpPost]
    public async Task<IActionResult> CrearLibro([FromBody] Libro libro)
    {
        // ✅ Validación
        if (string.IsNullOrEmpty(libro.Titulo))
            return BadRequest("El título es obligatorio");

        _context.Libros.Add(libro);
        await _context.SaveChangesAsync();

        return Ok(libro);
    }

    // PUT: api/Libros/1
    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarLibro(int id, Libro libro)
    {
        if (id != libro.Id)
            return BadRequest();

        _context.Entry(libro).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Libros/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarLibro(int id)
    {
        var libro = await _context.Libros.FindAsync(id);

        if (libro == null)
            return NotFound();

        _context.Libros.Remove(libro);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // GET: api/Libros/buscar?titulo=Clean
    [HttpGet("buscar")]
    public async Task<IActionResult> BuscarLibro(string titulo)
    {
        var libros = await _context.Libros
            .Where(l => l.Titulo.Contains(titulo))
            .ToListAsync();

        return Ok(libros);
    }
}