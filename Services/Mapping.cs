using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using System.Linq.Expressions;
namespace CompanyManagementAPI.Services;

public static class Mapping
{
    public static EmployeeSummary Summary(Employee e) => new(e.Id, e.FullName, e.Email, e.Salary, e.HireDate, e.DepartmentId);
    public static DepartmentResponse Department(Department d) => new(d.Id, d.Name, d.Description, d.Location, d.CreatedAt, d.Employees.OrderBy(e => e.Id).Select(Summary).ToList());
    public static readonly Expression<Func<Employee, EmployeeResponse>> Employee = e => new EmployeeResponse(
    e.Id, e.FullName, e.Email, e.Salary, e.HireDate, e.DepartmentId, new DepartmentInfo(e.Department.Id, e.Department.Name, e.Department.Description, e.Department.Location, e.Department.CreatedAt));
}
