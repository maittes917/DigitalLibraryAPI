using DigitalLibrary.Domain.Entities;
using DigitalLibrary.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalLibrary.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public AutoresController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAutores()
    {
        var autores = await _context.Autores.ToListAsync();

        return Ok(autores);
    }

    [HttpPost]
    public async Task<IActionResult> CrearAutor([FromBody] Autor autor)
    {
        _context.Autores.Add(autor);

        await _context.SaveChangesAsync();

        return Ok(autor);
    }
}