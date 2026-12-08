using System;
using Shared.DataTransferObjects.Teachers;

namespace ServiceAbstractionLayer;

public interface ITeacherService
{
    Task<IEnumerable<TeacherDto>> GetAllTeachersAsync();
    Task<TeacherDto> GetTeacherByIdAsync(int id);
    Task<TeacherDto> CreateTeacherAsync(CreateTeacherDto createTeacherDto);
    Task UpdateTeacherAsync(int id, UpdateTeacherDto updateTeacherDto);
    Task DeleteTeacherAsync(int id);
}
