using System;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer;
using Shared.DataTransferObjects.Teachers;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachersController(IServiceManager _serviceManager) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllTeachers()
    {
        var teachers = await _serviceManager.TeacherService.GetAllTeachersAsync();
        return Ok(teachers);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTeacherById(int id)
    {
        var teacher = await _serviceManager.TeacherService.GetTeacherByIdAsync(id);
        return Ok(teacher);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeacher(CreateTeacherDto createTeacherDto)
    {
        var teacher = await _serviceManager.TeacherService.CreateTeacherAsync(createTeacherDto);
        return CreatedAtAction(nameof(GetTeacherById), new { id = teacher.Id }, teacher);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTeacher(int id, UpdateTeacherDto updateTeacherDto)
    {
        await _serviceManager.TeacherService.UpdateTeacherAsync(id, updateTeacherDto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTeacher(int id)
    {
        await _serviceManager.TeacherService.DeleteTeacherAsync(id);
        return NoContent();
    }
}
