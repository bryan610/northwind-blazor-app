
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;

namespace Northwind.Api.Controllers
{
    public class ShipperDto
    {
        public int ShipperID { get; set; }
        public string? CompanyName { get; set; }
        public string? Phone { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ShippersController : ControllerBase
    {
        private readonly NorthwindContext _context;
        public ShippersController(NorthwindContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipperDto>>> GetShippers()
        {
            return await _context.Shippers.Select(s => new ShipperDto
            {
                ShipperID = s.ShipperID,
                CompanyName = s.CompanyName,
                Phone = s.Phone
            }).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShipperDto>> GetShipper(int id)
        {
            var s = await _context.Shippers.FindAsync(id);
            if (s == null) return NotFound();
            return new ShipperDto
            {
                ShipperID = s.ShipperID,
                CompanyName = s.CompanyName,
                Phone = s.Phone
            };
        }

        [HttpPost]
        public async Task<ActionResult<ShipperDto>> CreateShipper(ShipperDto dto)
        {
            var s = new Shippers
            {
                CompanyName = dto.CompanyName ?? string.Empty,
                Phone = dto.Phone
            };
            _context.Shippers.Add(s);
            await _context.SaveChangesAsync();
            dto.ShipperID = s.ShipperID;
            return CreatedAtAction(nameof(GetShipper), new { id = s.ShipperID }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShipper(int id, ShipperDto dto)
        {
            if (id != dto.ShipperID) return BadRequest();
            var s = await _context.Shippers.FindAsync(id);
            if (s == null) return NotFound();
            s.CompanyName = dto.CompanyName ?? string.Empty;
            s.Phone = dto.Phone;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShipper(int id)
        {
            var s = await _context.Shippers.FindAsync(id);
            if (s == null) return NotFound();
            _context.Shippers.Remove(s);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
