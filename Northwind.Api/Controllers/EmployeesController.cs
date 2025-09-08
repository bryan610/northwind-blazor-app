using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Northwind.Api.Data;

namespace Northwind.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly NorthwindContext _context;
    public EmployeesController(NorthwindContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
    {
        return await _context.Employees
            .Select(e => new EmployeeDto
            {
                EmployeeID = e.EmployeeID,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Title = e.Title,
                City = e.City,
                Country = e.Country
            })
            .ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
    {
        var e = await _context.Employees.FindAsync(id);
        if (e == null) return NotFound();
        var dto = new EmployeeDto
        {
            EmployeeID = e.EmployeeID,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Title = e.Title,
            City = e.City,
            Country = e.Country
        };
        return dto;
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee(EmployeeDto dto)
    {
        var employee = new Employees
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Title = dto.Title,
            City = dto.City,
            Country = dto.Country
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        dto.EmployeeID = employee.EmployeeID;
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeID }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, EmployeeDto dto)
    {
        if (id != dto.EmployeeID) return BadRequest();
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();
        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Title = dto.Title;
        employee.City = dto.City;
        employee.Country = dto.Country;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    public class EmployeeDto
    {
        public int EmployeeID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Title { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
    }
}
