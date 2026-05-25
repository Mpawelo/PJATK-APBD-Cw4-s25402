using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcManager.Data;
using PcManager.DTOs;
using PcManager.Models;

namespace PcManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PCsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetPCs()
    {
        var pcs = await _context.PCs
            .Select(p => new PCDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();

        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetPCComponents(int id)
    {
        var pcExists = await _context.PCs.AnyAsync(p => p.Id == id);
        if (!pcExists)
            return NotFound();

        var components = await _context.PCComponents
            .Include(pc => pc.Component)
            .Where(pc => pc.PCId == id)
            .Select(pc => new 
            {
                ComponentCode = pc.ComponentCode,
                Name = pc.Component.Name,
                Amount = pc.Amount
            })
            .ToListAsync();

        return Ok(components);
    }

    [HttpPost]
    public async Task<IActionResult> AddPC([FromBody] PCRequestDto dto)
    {
        var newPc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(newPc);
        await _context.SaveChangesAsync();

        var responseDto = new PCDto
        {
            Id = newPc.Id,
            Name = newPc.Name,
            Weight = newPc.Weight,
            Warranty = newPc.Warranty,
            CreatedAt = newPc.CreatedAt,
            Stock = newPc.Stock
        };

        return CreatedAtAction(nameof(GetPCs), new { id = newPc.Id }, responseDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePC(int id, [FromBody] PCRequestDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null)
            return NotFound();

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        
        var responseDto = new PCDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
        
        return Ok(responseDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePC(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null)
            return NotFound();

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}