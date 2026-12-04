using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record EmployeeResponse(
    int Id,
    string FullName,
    string Email,
    decimal Salary,
    DateTime HireDate,
    int DepartmentId,
    DepartmentInfo Department);
