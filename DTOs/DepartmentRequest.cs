using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record DepartmentRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(500)] string? Description,
    [StringLength(200)] string? Location);
