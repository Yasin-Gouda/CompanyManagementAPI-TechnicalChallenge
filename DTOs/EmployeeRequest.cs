using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record EmployeeRequest(
    [Required, StringLength(150)] string FullName,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Range(typeof(decimal), "0.01", "9999999999999999.99")] decimal Salary,
    [Required] DateTime? HireDate,
    [Range(1, int.MaxValue)] int DepartmentId);
