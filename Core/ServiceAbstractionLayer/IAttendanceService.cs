using System;
using Shared.DataTransferObjects.Attendances;

namespace ServiceAbstractionLayer;

public interface IAttendanceService
{
    Task<IEnumerable<AttendanceDto>> GetAllAttendanceAsync();
    Task<AttendanceDto> GetAttendanceByIdAsync(int id);
    Task<AttendanceDto> CreateAttendanceAsync(CreateAttendanceDto createAttendanceDto);
    Task UpdateAttendanceAsync(int id, UpdateAttendanceDto updateAttendanceDto);
    Task DeleteAttendanceAsync(int id);
}
