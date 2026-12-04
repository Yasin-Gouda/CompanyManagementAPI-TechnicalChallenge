using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record EmployeeSummary(
    int Id,
    string FullName,
    string Email,
    decimal Salary,
    DateTime HireDate,
    int DepartmentId);
