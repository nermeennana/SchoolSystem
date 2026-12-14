using System;
using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using ServiceAbstractionLayer;
using ServiceLayer.Specifications;
using Shared.DataTransferObjects.Attendances;

namespace ServiceLayer;

public class AttendanceService(IUnitOfWork _unitOfWork, IMapper _mapper) : IAttendanceService
{
    public async Task<IEnumerable<AttendanceDto>> GetAllAttendanceAsync()
    {
        var attendancesRepo = _unitOfWork.GetRepository<Attendance, int>();
        var attendances = await attendancesRepo.GetAllAsync();
        var attendanceDtos = _mapper.Map<IEnumerable<AttendanceDto>>(attendances);
        return attendanceDtos;
    }

    public async Task<AttendanceDto> GetAttendanceByIdAsync(int id)
    {
        var attendancesRepo = _unitOfWork.GetRepository<Attendance, int>();
        var attendance = await attendancesRepo.GetByIdAsync(id);
        if (attendance == null)
        {
            throw new AttendanceNotFoundException(id);
        }
        return _mapper.Map<AttendanceDto>(attendance);
    }

    public async Task<AttendanceDto> CreateAttendanceAsync(CreateAttendanceDto createAttendanceDto)
    {
        var attendancesRepo = _unitOfWork.GetRepository<Attendance, int>();

        var enrollmentRepo = _unitOfWork.GetRepository<Enrollment, int>();
        var enrollment = await enrollmentRepo.GetByIdAsync(createAttendanceDto.EnrollmentId);
        if (enrollment == null)
        {
            throw new EnrollmentNotFoundException(createAttendanceDto.EnrollmentId);
        }

        var existingAttendanceSpec = new AttendanceByEnrollmentDateSpecifications(createAttendanceDto.EnrollmentId, createAttendanceDto.Date);
        var existingAttendance = await attendancesRepo.GetByIdAsync(existingAttendanceSpec);
        if (existingAttendance != null)
        {
            throw new BadRequestException("Attendance for this enrollment on this date already exists.");
        }
        
        var attendance = _mapper.Map<Attendance>(createAttendanceDto);
        attendancesRepo.Add(attendance);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<AttendanceDto>(attendance);
    }

    public async Task UpdateAttendanceAsync(int id, UpdateAttendanceDto updateAttendanceDto)
    {
        var attendancesRepo = _unitOfWork.GetRepository<Attendance, int>();
        var attendance = await attendancesRepo.GetByIdAsync(id);
        if (attendance == null)
        {
            throw new AttendanceNotFoundException(id);
        }
        _mapper.Map(updateAttendanceDto, attendance);
        attendancesRepo.Update(attendance);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAttendanceAsync(int id)
    {
        var attendancesRepo = _unitOfWork.GetRepository<Attendance, int>();
        var attendance = await attendancesRepo.GetByIdAsync(id);
        if (attendance == null)
        {
            throw new AttendanceNotFoundException(id);
        }
        attendancesRepo.Delete(attendance);
        await _unitOfWork.SaveChangesAsync();
    }


}
