using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using AppApi.Data;
using System.ComponentModel;
using System.Text.Json;

namespace AppApi.Services;

public class EmployeeTools
{
    private readonly AppDbContext _db;

    public EmployeeTools(AppDbContext db) => _db = db;

    [KernelFunction]
    [Description("Get employee details by their ID number.")]
    public async Task<string> GetEmployeeById(
        [Description("The employee ID number")] int id)
    {
        var employee = await _db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return $"Employee with ID {id} not found.";

        return JsonSerializer.Serialize(new
        {
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.DateOfBirth,
            employee.AddressLine1,
            employee.AddressLine2,
            employee.Suburb,
            employee.Postcode,
            employee.State
        });
    }

    [KernelFunction]
    [Description("Search for employees by name (first name or last name). Returns matching employees.")]
    public async Task<string> SearchEmployees(
        [Description("Name keyword to search for")] string keyword)
    {
        var employees = await _db.Employees
            .AsNoTracking()
            .Where(e => e.FirstName.Contains(keyword) || e.LastName.Contains(keyword))
            .Take(10)
            .Select(e => new
            {
                e.Id,
                e.FirstName,
                e.LastName,
                e.Suburb,
                e.State
            })
            .ToListAsync();

        if (!employees.Any())
            return $"No employees found matching '{keyword}'.";

        return JsonSerializer.Serialize(employees);
    }

    [KernelFunction]
    [Description("Get a count of total employees in the database.")]
    public async Task<string> GetEmployeeCount()
    {
        var count = await _db.Employees.CountAsync();
        return $"Total employees: {count}";
    }

    [KernelFunction]
    [Description("Get all employees in a specific state (e.g., NSW, VIC, QLD).")]
    public async Task<string> GetEmployeesByState(
        [Description("State code (e.g., NSW, VIC, QLD)")] string state)
    {
        var employees = await _db.Employees
            .AsNoTracking()
            .Where(e => e.State == state.ToUpper())
            .Select(e => new
            {
                e.Id,
                e.FirstName,
                e.LastName,
                e.Suburb,
                e.State
            })
            .ToListAsync();

        if (!employees.Any())
            return $"No employees found in state '{state}'.";

        return JsonSerializer.Serialize(employees);
    }
}