using System.ComponentModel.DataAnnotations;
namespace CompanyManagementAPI.DTOs;

public record LoginRequest([Required, StringLength(100)] string Username, [Required, StringLength(256)] string Password);
public record DepartmentRequest([Required, StringLength(100)] string Name, [StringLength(500)] string? Description);
public record EmployeeRequest([Required, StringLength(100)] string Name, [Required, EmailAddress, StringLength(254)] string Email, [Range(typeof(decimal), "0", "9999999999999999.99")] decimal Salary, [Range(1, int.MaxValue)] int DepartmentId);
public record DepartmentResponse(int Id, string Name, string? Description);
public record EmployeeResponse(int Id, string Name, string Email, decimal Salary, int DepartmentId);
