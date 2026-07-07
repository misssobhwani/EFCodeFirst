using EmployeeDeptApi.Data;
using EmployeeDeptApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDeptApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/departments
    [HttpGet]
    public async Task<ActionResult<List<Department>>> GetDepartments()
    {
        var departments = await _db.Departments.ToListAsync();
        return Ok(departments);
    }

    // GET: api/departments/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Department>> GetDepartment(int id)
    {
        var department = await _db.Departments.FindAsync(id);

        if (department == null)
            return NotFound();

        return Ok(department);
    }

    // POST: api/departments
    [HttpPost]
    public async Task<ActionResult<Department>> CreateDepartment(Department department)
    {
        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDepartment),
            new { id = department.DepartmentId }, department);
    }

    // PUT: api/departments/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDepartment(int id, Department department)
    {
        if (id != department.DepartmentId)
            return BadRequest("URL id and body id do not match.");

        var existing = await _db.Departments.FindAsync(id);
        if (existing == null)
            return NotFound();

        existing.Name = department.Name;
        existing.Location = department.Location;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/departments/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}