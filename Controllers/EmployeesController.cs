using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppApi.Data;
using AppApi.Dtos;
using AppApi.Models;

namespace AppApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize] // This protects all endpoints in this controller
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;

    public EmployeesController(AppDbContext db) => _db = db;

    // READ - list
    // GET /api/employees
    [HttpGet]
    public async Task<ActionResult<List<Employee>>> GetAll()
    {
        var items = await _db.Employees
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync();

        return Ok(items);
    }

    // READ - single
    // GET /api/employees/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> GetById(int id)
    {
        var employee = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return NotFound();
        return Ok(employee);
    }

    // CREATE
    // POST /api/employees
    [HttpPost]
    public async Task<ActionResult<Employee>> Create([FromBody] EmployeeCreateUpdateDto dto)
    {
        var now = DateTime.UtcNow;

        var employee = new Employee
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            DateOfBirth = dto.DateOfBirth,
            AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2,
            Suburb = dto.Suburb,
            Postcode = dto.Postcode,
            State = dto.State,
            CreatedDate = now,
            ModifiedDate = now
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }
    
    // UPDATE
    // PUT /api/employees/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeCreateUpdateDto dto)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return NotFound();

        employee.FirstName = dto.FirstName.Trim();
        employee.LastName = dto.LastName.Trim();
        employee.DateOfBirth = dto.DateOfBirth;
        employee.AddressLine1 = dto.AddressLine1;
        employee.AddressLine2 = dto.AddressLine2;
        employee.Suburb = dto.Suburb;
        employee.Postcode = dto.Postcode;
        employee.State = dto.State;
        employee.ModifiedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE
    // DELETE /api/employees/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return NotFound();

        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}