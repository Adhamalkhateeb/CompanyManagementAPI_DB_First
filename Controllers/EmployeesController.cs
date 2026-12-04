using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementAPI.Controllers;

[ApiController, Authorize, Route("api/employees")]
public class EmployeesController(CompanyContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await Project(db.Employees).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var e = await db.Employees.FindAsync([id], ct);

        return e is null ? NotFound() : Ok(Map(e));
    }

    [HttpGet("department/{departmentId:int}")]
    public async Task<IActionResult> ByDepartment(int departmentId, CancellationToken ct)
    {
        if (!await db.Departments.AnyAsync(d => d.Id == departmentId, ct))
            return NotFound();

        return Ok(
            await Project(db.Employees.Where(e => e.DepartmentId == departmentId)).ToListAsync(ct)
        );
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(EmployeeRequest request, CancellationToken ct)
    {
        var error = await Validate(request, 0, ct);

        if (error is not null)
            return error;

        var employee = new Employee();

        Apply(employee, request);
        db.Employees.Add(employee);
        error = await Save(ct);

        return error ?? CreatedAtAction(nameof(Get), new { id = employee.Id }, Map(employee));
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, EmployeeRequest request, CancellationToken ct)
    {
        var employee = await db.Employees.FindAsync([id], ct);

        if (employee is null)
            return NotFound();

        var error = await Validate(request, id, ct);

        if (error is not null)
            return error;

        Apply(employee, request);

        return await Save(ct) ?? NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var employee = await db.Employees.FindAsync([id], ct);

        if (employee is null)
            return NotFound();

        db.Employees.Remove(employee);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    async Task<IActionResult?> Validate(EmployeeRequest request, int id, CancellationToken ct)
    {
        if (!await db.Departments.AnyAsync(d => d.Id == request.DepartmentId, ct))
            return BadRequest(new { message = "Invalid department" });

        if (await db.Employees.AnyAsync(e => e.Email == request.Email.Trim() && e.Id != id, ct))
            return Conflict(new { message = "Email already exists" });

        return null;
    }

    static void Apply(Employee employee, EmployeeRequest request)
    {
        employee.Name = request.Name.Trim();
        employee.Email = request.Email.Trim();
        employee.Salary = request.Salary;
        employee.DepartmentId = request.DepartmentId;
    }

    private async Task<IActionResult?> Save(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return null;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Email already exists" });
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return BadRequest(new { message = "Invalid department or constraint violation" });
        }
    }

    private static EmployeeResponse Map(Employee employee) =>
        new(employee.Id, employee.Name, employee.Email, employee.Salary, employee.DepartmentId);

    private IQueryable<EmployeeResponse> Project(IQueryable<Employee> query) =>
        query
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .Select(e => new EmployeeResponse(e.Id, e.Name, e.Email, e.Salary, e.DepartmentId));
}
