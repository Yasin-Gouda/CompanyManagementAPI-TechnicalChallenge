using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record DepartmentInfo(
    int Id,
    string Name,
    string Description,
    string Location,
    DateTime CreatedAt);
