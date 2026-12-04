using CompanyManagementAPI.DTOs;
using CompanyManagementAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementAPI.Controllers;

[ApiController, Authorize, Route("api/departments")]
public class DepartmentsController(CompanyContext db) : ControllerBase
{
    static DepartmentResponse Map(Department department) =>
        new(department.Id, department.Name, department.Description);

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(
            await db
                .Departments.AsNoTracking()
                .OrderBy(d => d.Id)
                .Select(d => new DepartmentResponse(d.Id, d.Name, d.Description))
                .ToListAsync(ct)
        );

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct)
    {
        var d = await db.Departments.FindAsync([id], ct);
        return d is null ? NotFound() : Ok(Map(d));
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(DepartmentRequest request, CancellationToken ct)
    {
        var d = new Department { Name = request.Name.Trim(), Description = request.Description };
        db.Departments.Add(d);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Get), new { id = d.Id }, Map(d));
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, DepartmentRequest request, CancellationToken ct)
    {
        var d = await db.Departments.FindAsync([id], ct);
        if (d is null)
            return NotFound();

        d.Name = request.Name.Trim();
        d.Description = request.Description;

        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var d = await db.Departments.FindAsync([id], ct);
        if (d is null)
            return NotFound();

        if (await db.Employees.AnyAsync(e => e.DepartmentId == id, ct))
            return Conflict(new { message = "Department contains employees" });

        db.Departments.Remove(d);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return Conflict(new { message = "Department contains employees" });
        }

        return NoContent();
    }
}
