using DigitalLibrary.Domain.Entities;
using DigitalLibrary.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrestamosController : ControllerBase
{
    private readonly AppDbContext _context;

    public PrestamosController(AppDbContext context)
    {
        _context = context;
    }

    // ✅ GET
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var prestamos = await _context.Prestamos
            .Include(p => p.Ejemplar)
            .ToListAsync();

        return Ok(prestamos);
    }

    // ✅ POST (crear préstamo)
    [HttpPost]
    public async Task<IActionResult> Post(Prestamo prestamo)
    {
        _context.Prestamos.Add(prestamo);
        await _context.SaveChangesAsync();

        return Ok(prestamo);
    }

    // ✅ PUT devolver
    [HttpPut("devolver/{id}")]
    public async Task<IActionResult> DevolverLibro(int id)
    {
        var prestamo = await _context.Prestamos
            .Include(p => p.Ejemplar)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prestamo == null)
            return NotFound("Préstamo no encontrado");

        if (prestamo.FechaDevuelto != null)
            return BadRequest("El libro ya fue devuelto");

        if (prestamo.Ejemplar == null)
            return BadRequest("Ejemplar no encontrado");

        prestamo.FechaDevuelto = DateTime.Now;

        if (prestamo.FechaDevuelto > prestamo.FechaDevolucion)
        {
            var diasRetraso =
                (prestamo.FechaDevuelto.Value - prestamo.FechaDevolucion).Days;

            prestamo.Multa = diasRetraso * 5;
        }
        else
        {
            prestamo.Multa = 0;
        }

        prestamo.Ejemplar.Disponible = true;

        await _context.SaveChangesAsync();

        return Ok(prestamo);
    }
}

