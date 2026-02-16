using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RapidLog.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;

namespace RapidLog.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ShipmentsController : ControllerBase
{
    private readonly RapidLogDbContext _context;

    public ShipmentsController(RapidLogDbContext context)
    {
        _context = context;
    }

    // GET: api/shipments
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var shipments = await _context.Shipments.ToListAsync();
        return Ok(shipments);
    }
}
