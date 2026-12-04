using CompanyManagementAPI.Data;
using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using CompanyManagementAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly CompanyContext _context;
    public DepartmentsController(CompanyContext context)
    {
        _context = context;
    }

    private IQueryable<Department> ReadDepartments() => _context.Departments.AsNoTracking().Include(d => d.Employees);
    [HttpGet]
    public async Task<IActionResult> GetAllDepartments(CancellationToken cancellationToken)
    {
        return Ok((await ReadDepartments()
            .OrderBy(d => d.Id)
            .ToListAsync(cancellationToken))
            .Select(Mapping.Department));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetDepartmentById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var department = await ReadDepartments().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);
        return department is null ? NotFound() : Ok(Mapping.Department(department));
    }

    [HttpPost]
    public async Task<IActionResult> CreateDepartment(
        DepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var department = new Department
        {
            CreatedAt = DateTime.UtcNow
        };
        SetDepartmentValues(department, request);
        _context.Departments.Add(department);
        await _context.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetDepartmentById), new { id = department.Id }, Mapping.Department(department));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDepartment(
        [FromRoute] int id,
        DepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var department = await _context.Departments.FindAsync(new object[] { id }, cancellationToken);
        if (department is null)
        {
            return NotFound();
        }
        SetDepartmentValues(department, request);
        await _context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDepartment(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var department = await _context.Departments.FindAsync(new object[] { id }, cancellationToken);
        if (department is null)
        {
            return NotFound();
        }
        if (await _context.Employees.AnyAsync(e => e.DepartmentId == id, cancellationToken))
        {
            return Occupied();
        }
        _context.Departments.Remove(department);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return Occupied();
        }
        return NoContent();
    }

    [HttpGet("{departmentId:int}/employees")]
    public async Task<IActionResult> GetDepartmentEmployees(
        [FromRoute] int departmentId,
        CancellationToken cancellationToken)
    {
        if (!await _context.Departments.AnyAsync(d => d.Id == departmentId, cancellationToken))
        {
            return NotFound();
        }
        return Ok(await _context.Employees.AsNoTracking().Where(e => e.DepartmentId == departmentId)
        .OrderBy(e => e.Id).Select(Mapping.Employee).ToListAsync(cancellationToken));
    }

    [HttpGet("{departmentId:int}/employees/{employeeId:int}")]
    public async Task<IActionResult> GetEmployeeInDepartment(
        [FromRoute] int departmentId,
        [FromRoute] int employeeId,
        CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .Where(e => e.DepartmentId == departmentId && e.Id == employeeId)
        .Select(Mapping.Employee).SingleOrDefaultAsync(cancellationToken);
        return employee is null ? NotFound() : Ok(employee);
    }

    private IActionResult Occupied() => Conflict(new { message = "Department contains employees. Move or delete them first." });
    private static void SetDepartmentValues(Department department, DepartmentRequest request)
    {
        department.Name = request.Name.Trim();
        department.Description = request.Description?.Trim() ?? string.Empty;
        department.Location = request.Location?.Trim() ?? string.Empty;
    }
}
