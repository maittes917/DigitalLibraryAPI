using DigitalLibrary.Domain.Entities;
using DigitalLibrary.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReservasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Reservas
    [HttpGet]
    public async Task<IActionResult> GetReservas()
    {
        var reservas = await _context.Reservas
            .Include(r => r.Usuario)
            .Include(r => r.Libro)
            .ToListAsync();

        return Ok(reservas);
    }

    // POST: api/Reservas
    [HttpPost]
    public async Task<IActionResult> CrearReserva([FromBody] Reserva reserva)
    {
        _context.Reservas.Add(reserva);

        await _context.SaveChangesAsync();

        return Ok(reserva);
    }
}