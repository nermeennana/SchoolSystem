using System;
using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using ServiceAbstractionLayer;
using ServiceLayer.Specifications;
using Shared.DataTransferObjects.Enrollments;
using Shared.Enums;

namespace ServiceLayer;

public class EnrollmentService(IUnitOfWork _unitOfWork, IMapper _mapper) : IEnrollmentService
{
    
    public async Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync()
    {
        var enrollmentsRepo = _unitOfWork.GetRepository<Enrollment, int>();
        var specification = new EnrollmentWithStudentAndTeacherSpecifications();
        var enrollments = await enrollmentsRepo.GetAllAsync(specification);
        var enrollmentDtos = _mapper.Map<IEnumerable<EnrollmentDto>>(enrollments);
        return enrollmentDtos;
    }

    public async Task<EnrollmentDto> GetEnrollmentByIdAsync(int id)
    {
        var enrollmentRepo = _unitOfWork.GetRepository<Enrollment, int>();
        var specification = new EnrollmentWithStudentAndTeacherSpecifications(id);
        var enrollment = await enrollmentRepo.GetByIdAsync(specification);

        if (enrollment == null)
        {
            throw new EnrollmentNotFoundException(id);
        }

        var enrollmentDto = _mapper.Map<EnrollmentDto>(enrollment);
        return enrollmentDto;
    }

    public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto createEnrollmentDto)
    {
        var enrollmentsRepo = _unitOfWork.GetRepository<Enrollment, int>();

        var studentRepo = _unitOfWork.GetRepository<Student, int>();
        var student = await studentRepo.GetByIdAsync(createEnrollmentDto.StudentId);
        if (student == null)
        {
            throw new StudentNotFoundException(createEnrollmentDto.StudentId);
        }

        var teacherRepo = _unitOfWork.GetRepository<Teacher, int>();
        var teacher = await teacherRepo.GetByIdAsync(createEnrollmentDto.TeacherId);
        if (teacher == null)
        {
            throw new TeacherNotFoundException(createEnrollmentDto.TeacherId);
        }

        var existingEnrollmentSpec = new EnrollmentByStudentTeacherYearSpecifications(createEnrollmentDto.StudentId, createEnrollmentDto.TeacherId, createEnrollmentDto.Year);
        var existingEnrollment = await enrollmentsRepo.GetByIdAsync(existingEnrollmentSpec);
        if (existingEnrollment != null)
        {
            throw new BadRequestException("This student is already enrolled with this teacher in this year.");
        }

        var enrollment = _mapper.Map<Enrollment>(createEnrollmentDto);
        enrollment.Student = student;
        enrollment.Teacher = teacher;
        enrollment.Status = EnrollmentStatus.Enrolled;

        enrollmentsRepo.Add(enrollment);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<EnrollmentDto>(enrollment);
    }

    public async Task UpdateEnrollmentAsync(int id, UpdateEnrollmentDto updateEnrollmentDto)
    {
        var enrollmentRepo = _unitOfWork.GetRepository<Enrollment, int>();
        var enrollment = await enrollmentRepo.GetByIdAsync(id);

        if (enrollment == null)
        {
            throw new EnrollmentNotFoundException(id);
        }

        _mapper.Map(updateEnrollmentDto, enrollment);
        enrollmentRepo.Update(enrollment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteEnrollmentAsync(int id)
    {
        var enrollmentRepo = _unitOfWork.GetRepository<Enrollment, int>();
        var enrollment = await enrollmentRepo.GetByIdAsync(id);

        if (enrollment == null)
        {
            throw new EnrollmentNotFoundException(id);
        }

        enrollmentRepo.Delete(enrollment);
        await _unitOfWork.SaveChangesAsync();
    }

}
