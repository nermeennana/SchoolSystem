using System;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer;
using Shared.DataTransferObjects.Enrollments;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(IServiceManager _serviceManager) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllEnrollments()
    {
        var enrollments = await _serviceManager.EnrollmentService.GetAllEnrollmentsAsync();
        return Ok(enrollments);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEnrollmentById(int id)
    {
        var enrollment = await _serviceManager.EnrollmentService.GetEnrollmentByIdAsync(id);
        return Ok(enrollment);
    }
    [HttpPost]
    public async Task<IActionResult> CreateEnrollment(CreateEnrollmentDto enrollmentDto)
    {
        var enrollment = await _serviceManager.EnrollmentService.CreateEnrollmentAsync(enrollmentDto);
        return CreatedAtAction(nameof(GetEnrollmentById), new { id = enrollment.Id }, enrollment);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateEnrollment(int id, UpdateEnrollmentDto enrollmentDto)
    {
        await _serviceManager.EnrollmentService.UpdateEnrollmentAsync(id, enrollmentDto);
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEnrollment(int id)
    {
        await _serviceManager.EnrollmentService.DeleteEnrollmentAsync(id);
        return NoContent();
    }
}
