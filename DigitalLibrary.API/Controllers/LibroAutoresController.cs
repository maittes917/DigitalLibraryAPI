using DigitalLibrary.Domain.Entities;
using DigitalLibrary.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibroAutoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public LibroAutoresController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/LibroAutores
    [HttpPost]
    public async Task<IActionResult> CrearRelacion([FromBody] LibroAutor libroAutor)
    {
        _context.LibroAutores.Add(libroAutor);

        await _context.SaveChangesAsync();

        return Ok(libroAutor);
    }

    // GET: api/LibroAutores
    [HttpGet]
    public async Task<IActionResult> GetRelaciones()
    {
        var relaciones = await _context.LibroAutores
            .Include(x => x.Libro)
            .Include(x => x.Autor)
            .ToListAsync();

        return Ok(relaciones);
    }
}