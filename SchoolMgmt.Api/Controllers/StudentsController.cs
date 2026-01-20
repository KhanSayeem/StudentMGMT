using Microsoft.AspNetCore.Mvc;
using SchoolMgmt.Bll.Dtos;
using SchoolMgmt.Bll.Interfaces;

namespace SchoolMgmt.Api.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentDto>>> GetAll()
    {
        var students = await _studentService.GetAllAsync();
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDetailDto>> GetById(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student is null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> Create(CreateStudentDto dto)
    {
        var created = await _studentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        var updated = await _studentService.UpdateAsync(id, dto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:int}/pay")]
    public async Task<IActionResult> PayFees(int id)
    {
        var paid = await _studentService.PayFeesAsync(id);
        if (!paid)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id:int}/grades")]
    public async Task<IActionResult> AssignGrade(int id, AssignGradeDto dto)
    {
        var updated = await _studentService.AssignGradeAsync(id, dto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}
