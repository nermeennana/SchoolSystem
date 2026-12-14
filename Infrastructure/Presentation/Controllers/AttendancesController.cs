using System;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstractionLayer;
using Shared.DataTransferObjects.Attendances;

namespace Presentation.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AttendancesController(IServiceManager _serviceManager) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAttendances()
    {
        var attendances = await _serviceManager.AttendanceService.GetAllAttendanceAsync();
        return Ok(attendances);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAttendanceById(int id)
    {
        var attendance = await _serviceManager.AttendanceService.GetAttendanceByIdAsync(id);
        return Ok(attendance);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAttendance(CreateAttendanceDto attendanceDto)
    {
        var attendance = await _serviceManager.AttendanceService.CreateAttendanceAsync(attendanceDto);
        return CreatedAtAction(nameof(GetAttendanceById), new { id = attendance.Id }, attendance);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAttendance(int id, UpdateAttendanceDto attendanceDto)
    {
        await _serviceManager.AttendanceService.UpdateAttendanceAsync(id, attendanceDto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAttendance(int id)
    {
        await _serviceManager.AttendanceService.DeleteAttendanceAsync(id);
        return NoContent();
    }
}
