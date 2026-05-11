using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetroAtivos324117266.Data;
using PetroAtivos324117266.Models;

namespace PetroAtivos324117266.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AtivosController : ControllerBase
{
    private readonly AppDbContext _context;

    public AtivosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ativo>>> GetAtivos()
    {
        return await _context.Ativos.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Ativo>> PostAtivo(Ativo ativo)
    {
        _context.Ativos.Add(ativo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAtivos), new { id = ativo.Id }, ativo);
    }
}