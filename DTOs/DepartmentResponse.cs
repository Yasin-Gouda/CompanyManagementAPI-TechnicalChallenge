using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record DepartmentResponse(
    int Id,
    string Name,
    string Description,
    string Location,
    DateTime CreatedAt,
    IReadOnlyList<EmployeeSummary> Employees);
