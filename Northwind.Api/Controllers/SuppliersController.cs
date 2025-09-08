
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;

namespace Northwind.Api.Controllers
{
    public class SupplierDto
    {
        public int SupplierID { get; set; }
        public string? CompanyName { get; set; }
        public string? ContactName { get; set; }
        public string? ContactTitle { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? HomePage { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly NorthwindContext _context;
        public SuppliersController(NorthwindContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierDto>>> GetSuppliers()
        {
            return await _context.Suppliers.Select(s => new SupplierDto
            {
                SupplierID = s.SupplierID,
                CompanyName = s.CompanyName,
                ContactName = s.ContactName,
                ContactTitle = s.ContactTitle,
                Address = s.Address,
                City = s.City,
                Region = s.Region,
                PostalCode = s.PostalCode,
                Country = s.Country,
                Phone = s.Phone,
                Fax = s.Fax,
                HomePage = s.HomePage
            }).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDto>> GetSupplier(int id)
        {
            var s = await _context.Suppliers.FindAsync(id);
            if (s == null) return NotFound();
            return new SupplierDto
            {
                SupplierID = s.SupplierID,
                CompanyName = s.CompanyName,
                ContactName = s.ContactName,
                ContactTitle = s.ContactTitle,
                Address = s.Address,
                City = s.City,
                Region = s.Region,
                PostalCode = s.PostalCode,
                Country = s.Country,
                Phone = s.Phone,
                Fax = s.Fax,
                HomePage = s.HomePage
            };
        }

        [HttpPost]
        public async Task<ActionResult<SupplierDto>> CreateSupplier(SupplierDto dto)
        {
            var s = new Suppliers
            {
                CompanyName = dto.CompanyName ?? string.Empty,
                ContactName = dto.ContactName,
                ContactTitle = dto.ContactTitle,
                Address = dto.Address,
                City = dto.City,
                Region = dto.Region,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                Phone = dto.Phone,
                Fax = dto.Fax,
                HomePage = dto.HomePage
            };
            _context.Suppliers.Add(s);
            await _context.SaveChangesAsync();
            dto.SupplierID = s.SupplierID;
            return CreatedAtAction(nameof(GetSupplier), new { id = s.SupplierID }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, SupplierDto dto)
        {
            if (id != dto.SupplierID) return BadRequest();
            var s = await _context.Suppliers.FindAsync(id);
            if (s == null) return NotFound();
            s.CompanyName = dto.CompanyName ?? string.Empty;
            s.ContactName = dto.ContactName;
            s.ContactTitle = dto.ContactTitle;
            s.Address = dto.Address;
            s.City = dto.City;
            s.Region = dto.Region;
            s.PostalCode = dto.PostalCode;
            s.Country = dto.Country;
            s.Phone = dto.Phone;
            s.Fax = dto.Fax;
            s.HomePage = dto.HomePage;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var s = await _context.Suppliers.FindAsync(id);
            if (s == null) return NotFound();
            _context.Suppliers.Remove(s);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
