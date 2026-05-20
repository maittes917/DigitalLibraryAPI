using DigitalLibrary.Domain.Entities;
using DigitalLibrary.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EjemplaresController : ControllerBase
{
    private readonly AppDbContext _context;

    public EjemplaresController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Ejemplares
    [HttpGet]
    public async Task<IActionResult> GetEjemplares()
    {
        var ejemplares = await _context.Ejemplares
            .Include(e => e.Libro)
            .ToListAsync();

        return Ok(ejemplares);
    }

    // POST: api/Ejemplares
    [HttpPost]
    public async Task<IActionResult> CrearEjemplar([FromBody] Ejemplar ejemplar)
    {
        _context.Ejemplares.Add(ejemplar);

        await _context.SaveChangesAsync();

        return Ok(ejemplar);
    }
}