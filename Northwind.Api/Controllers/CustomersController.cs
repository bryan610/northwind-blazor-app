
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;

namespace Northwind.Api.Controllers
{
    public class CustomerDto
    {
        public string CustomerID { get; set; } = string.Empty;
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
    }

    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
        {
            var customers = await _context.Customers.Select(c => new CustomerDto
            {
                CustomerID = c.CustomerID,
                CompanyName = c.CompanyName,
                ContactName = c.ContactName,
                ContactTitle = c.ContactTitle,
                Address = c.Address,
                City = c.City,
                Region = c.Region,
                PostalCode = c.PostalCode,
                Country = c.Country,
                Phone = c.Phone,
                Fax = c.Fax
            }).ToListAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetById(string id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();
            var dto = new CustomerDto
            {
                CustomerID = c.CustomerID,
                CompanyName = c.CompanyName,
                ContactName = c.ContactName,
                ContactTitle = c.ContactTitle,
                Address = c.Address,
                City = c.City,
                Region = c.Region,
                PostalCode = c.PostalCode,
                Country = c.Country,
                Phone = c.Phone,
                Fax = c.Fax
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create(CustomerDto dto)
        {
            var c = new Customers
            {
                CustomerID = dto.CustomerID ?? string.Empty,
                CompanyName = dto.CompanyName ?? string.Empty,
                ContactName = dto.ContactName,
                ContactTitle = dto.ContactTitle,
                Address = dto.Address,
                City = dto.City,
                Region = dto.Region,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                Phone = dto.Phone,
                Fax = dto.Fax
            };
            _context.Customers.Add(c);
            await _context.SaveChangesAsync();
            dto.CustomerID = c.CustomerID;
            return CreatedAtAction(nameof(GetById), new { id = c.CustomerID }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, CustomerDto dto)
        {
            if (id != dto.CustomerID) return BadRequest();
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();
            c.CompanyName = dto.CompanyName ?? string.Empty;
            c.ContactName = dto.ContactName;
            c.ContactTitle = dto.ContactTitle;
            c.Address = dto.Address;
            c.City = dto.City;
            c.Region = dto.Region;
            c.PostalCode = dto.PostalCode;
            c.Country = dto.Country;
            c.Phone = dto.Phone;
            c.Fax = dto.Fax;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound();
            _context.Customers.Remove(c);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
