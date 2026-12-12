using System;
using Shared.DataTransferObjects.Enrollments;

namespace ServiceAbstractionLayer;

public interface IEnrollmentService
{
    Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync();
    Task<EnrollmentDto> GetEnrollmentByIdAsync(int id);
    Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto createEnrollmentDto);
    Task UpdateEnrollmentAsync(int id, UpdateEnrollmentDto updateEnrollmentDto);
    Task DeleteEnrollmentAsync(int id);
}
