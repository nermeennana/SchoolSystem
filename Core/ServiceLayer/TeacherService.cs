using System;
using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using Microsoft.AspNetCore.Identity;
using ServiceAbstractionLayer;
using Shared.DataTransferObjects.Teachers;
using ServiceLayer.Specifications;
using Shared.Constants;

namespace ServiceLayer;

public class TeacherService(IUnitOfWork _unitOfWork, IMapper _mapper, UserManager<AppUser> _userManager) : ITeacherService
{
    public async Task<IEnumerable<TeacherDto>> GetAllTeachersAsync()
    {
        var teacherRepo = _unitOfWork.GetRepository<Teacher, int>();
        var specification = new TeacherWithSubjectSpecifications();
        var teachers = await teacherRepo.GetAllAsync(specification);
        var teacherDtos = _mapper.Map<IEnumerable<TeacherDto>>(teachers);

        return teacherDtos;
    }
    public async Task<TeacherDto> GetTeacherByIdAsync(int id)
    {
        var teacherRepo = _unitOfWork.GetRepository<Teacher, int>();
        var specification = new TeacherWithSubjectSpecifications(id);
        var teacher = await teacherRepo.GetByIdAsync(specification);
        if(teacher == null)
        {
            throw new TeacherNotFoundException(id);
        }
        var teacherDto = _mapper.Map<TeacherDto>(teacher);

        return teacherDto;
    }
    public async Task<TeacherDto> CreateTeacherAsync(CreateTeacherDto createTeacherDto)
    {
        var subjectRepo = _unitOfWork.GetRepository<Subject, int>();
        var subject = await subjectRepo.GetByIdAsync(createTeacherDto.SubjectId); 
        if(subject == null)
        {
            throw new SubjectNotFoundException(createTeacherDto.SubjectId);
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var user = new AppUser
                {
                    UserName = createTeacherDto.Email,
                    Email = createTeacherDto.Email,
                    EmailConfirmed = true
                };
    
            var result = await _userManager.CreateAsync(user, createTeacherDto.Password);
            if (!result.Succeeded)
            {
                throw new BadRequestException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
            
            var roleResult = await _userManager.AddToRoleAsync(user, Roles.Teacher);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to assign teacher role");
            }
            var teacher = _mapper.Map<Teacher>(createTeacherDto);
            teacher.UserId = user.Id;
            teacher.Subject = subject;
    
            var teacherRepo = _unitOfWork.GetRepository<Teacher, int>();
            teacherRepo.Add(teacher);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            return _mapper.Map<TeacherDto>(teacher);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
    public async Task UpdateTeacherAsync(int id, UpdateTeacherDto updateTeacherDto)
    {
        var teacherRepo = _unitOfWork.GetRepository<Teacher, int>();
        var teacher = await teacherRepo.GetByIdAsync(id);
        if(teacher == null)
        {
            throw new TeacherNotFoundException(id);
        }

        var subjectRepo = _unitOfWork.GetRepository<Subject, int>();
        var subject = await subjectRepo.GetByIdAsync(updateTeacherDto.SubjectId);
        if(subject == null)
        {
            throw new SubjectNotFoundException(updateTeacherDto.SubjectId);
        }

        _mapper.Map(updateTeacherDto, teacher);
        teacherRepo.Update(teacher);
        await _unitOfWork.SaveChangesAsync();
    }
    public async Task DeleteTeacherAsync(int id)
    {
        var teacherRepo = _unitOfWork.GetRepository<Teacher, int>();
        var teacher = await teacherRepo.GetByIdAsync(id);
        if(teacher == null)
        {
            throw new TeacherNotFoundException(id);
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            teacher.IsDeleted = true;
            teacherRepo.Update(teacher);   
            await _unitOfWork.SaveChangesAsync();

            var user = await _userManager.FindByIdAsync(teacher.UserId);
            if (user == null)
            {
                throw new InvalidOperationException("Teacher user not found.");
            }

            var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Failed to lock out teacher user.");
            }
            await _unitOfWork.CommitTransactionAsync();
        }
        catch (System.Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
