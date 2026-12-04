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
public class EmployeesController : ControllerBase
{
    private readonly CompanyContext _context;
    public EmployeesController(CompanyContext context)
    {
        _context = context;
    }

    private IQueryable<Employee> ReadEmployees() => _context.Employees.AsNoTracking();
    [HttpGet]
    public async Task<IActionResult> GetAllEmployees(
        CancellationToken cancellationToken,
        [FromQuery] int? pageNumber = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string sort = "id")
    {
        return await ListEmployees(ReadEmployees(), pageNumber, pageSize, sort, cancellationToken);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEmployeeById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var employee = await ReadEmployees()
            .Where(e => e.Id == id)
            .Select(Mapping.Employee)
            .SingleOrDefaultAsync(cancellationToken);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(
        EmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = new Employee();
        var error = await SetEmployeeValues(employee, request, cancellationToken);
        if (error is not null)
        {
            return error;
        }
        _context.Employees.Add(employee);
        error = await SaveEmployeeAsync(cancellationToken);
        if (error is not null)
        {
            return error;
        }
        var response = await ReadEmployees()
            .Where(e => e.Id == employee.Id)
            .Select(Mapping.Employee)
            .SingleAsync(cancellationToken);
        return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEmployee(
        [FromRoute] int id,
        EmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _context.Employees.FindAsync(new object[] { id }, cancellationToken);
        if (employee is null)
        {
            return NotFound();
        }
        var error = await SetEmployeeValues(employee, request, cancellationToken);
        if (error is not null)
        {
            return error;
        }
        return await SaveEmployeeAsync(cancellationToken) ?? NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEmployee([FromRoute] int id, CancellationToken cancellationToken)
    {
        var employee = await _context.Employees.FindAsync(new object[] { id }, cancellationToken);
        if (employee is null)
        {
            return NotFound();
        }
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("department/{departmentId:int}")]
    public async Task<IActionResult> GetEmployeesByDepartment(
        [FromRoute] int departmentId,
        CancellationToken cancellationToken)
    {
        if (!await _context.Departments.AnyAsync(d => d.Id == departmentId, cancellationToken))
        {
            return NotFound();
        }
        return Ok(await ReadEmployees()
            .Where(e => e.DepartmentId == departmentId)
            .OrderBy(e => e.Id)
            .Select(Mapping.Employee)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("salary/{salary:decimal}")]
    public async Task<IActionResult> GetEmployeesBySalary(
        [FromRoute] decimal salary,
        CancellationToken cancellationToken)
    {
        if (salary <= 0)
        {
            return BadRequest(new { message = "Salary must be positive." });
        }
        return Ok(await ReadEmployees()
            .Where(e => e.Salary == salary)
            .OrderBy(e => e.Id)
            .Select(Mapping.Employee)
            .ToListAsync(cancellationToken));
    }

    [HttpGet("search/{name?}")]
    public async Task<IActionResult> SearchEmployees(
        [FromRoute] string? name,
        CancellationToken cancellationToken)
    {
        return await Search(name, cancellationToken);
    }

    [HttpGet("name/{name:alpha}")]
    public async Task<IActionResult> SearchAlphabeticName(
        [FromRoute] string name,
        CancellationToken cancellationToken)
    {
        return await Search(name, cancellationToken);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> FilterEmployees(
        CancellationToken cancellationToken,
        [FromQuery] int? departmentId,
        [FromQuery] decimal? minSalary,
        [FromQuery] decimal? maxSalary,
        [FromQuery] int? pageNumber = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] string sort = "id")
    {
        if (departmentId <= 0 || minSalary < 0 || maxSalary < 0 || minSalary > maxSalary)
        {
            return BadRequest(new { message = "Invalid department ID or salary range." });
        }
        if (departmentId.HasValue && !await _context.Departments.AnyAsync(d => d.Id == departmentId.Value, cancellationToken))
        {
            return NotFound();
        }
        var query = ReadEmployees();
        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        }
        if (minSalary.HasValue)
        {
            query = query.Where(e => e.Salary >= minSalary.Value);
        }
        if (maxSalary.HasValue)
        {
            query = query.Where(e => e.Salary <= maxSalary.Value);
        }
        return await ListEmployees(query, pageNumber, pageSize, sort, cancellationToken);
    }

    private async Task<IActionResult> Search(string? name, CancellationToken cancellationToken)
    {
        var query = ReadEmployees();
        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(e => e.FullName.Contains(name.Trim()));
        }
        return Ok(await query.OrderBy(e => e.Id).Select(Mapping.Employee).ToListAsync(cancellationToken));
    }

    private async Task<IActionResult> ListEmployees(
        IQueryable<Employee> query,
        int? pageNumber,
        int? pageSize,
        string sort,
        CancellationToken cancellationToken)
    {
        if (pageNumber is < 1 or > 1000000 || pageSize is < 1 or > 100 || sort is not ("id" or "salaryAsc" or "salaryDesc"))
        {
            return BadRequest(new { message = "Invalid pagination or sort. Use id, salaryAsc or salaryDesc." });
        }
        query = sort switch
        {
            "salaryAsc" => query
                .OrderBy(e => e.Salary)
                .ThenBy(e => e.Id),
            "salaryDesc" => query
                .OrderByDescending(e => e.Salary)
                .ThenBy(e => e.Id),
            _ => query
                .OrderBy(e => e.Id)
        };
        if (pageNumber.HasValue || pageSize.HasValue)
        {
            int size = pageSize ?? 20;
            Response.Headers["X-Total-Count"] = (await query.CountAsync(cancellationToken)).ToString();
            query = query.Skip(((pageNumber ?? 1) - 1) * size).Take(size);
        }
        return Ok(await query.Select(Mapping.Employee).ToListAsync(cancellationToken));
    }

    private async Task<IActionResult?> SetEmployeeValues(
        Employee employee,
        EmployeeRequest request,
        CancellationToken cancellationToken)
    {
        if (decimal.Round(request.Salary, 2) != request.Salary)
        {
            return BadRequest(new { message = "Salary may have at most two decimal places." });
        }
        if (!await _context.Departments.AnyAsync(d => d.Id == request.DepartmentId, cancellationToken))
        {
            return BadRequest(new { message = "Invalid DepartmentId." });
        }
        var email = request.Email.Trim();
        if (await _context.Employees.AnyAsync(e => e.Email == email && e.Id != employee.Id, cancellationToken))
        {
            return Conflict(new { message = "Email already exists." });
        }
        employee.FullName = request.FullName.Trim();
        employee.Email = email;
        employee.Salary = request.Salary;
        employee.HireDate = request.HireDate!.Value;
        employee.DepartmentId = request.DepartmentId;
        return null;
    }

    private async Task<IActionResult?> SaveEmployeeAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return null;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Email already exists." });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return BadRequest(new { message = "Invalid department or salary." });
        }
    }
}
