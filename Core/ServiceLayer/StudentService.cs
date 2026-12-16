using System;
using System.Transactions;
using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models;
using Microsoft.AspNetCore.Identity;
using ServiceAbstractionLayer;
using Shared.Constants;
using Shared.DataTransferObjects.Students;

namespace ServiceLayer;

public class StudentService(IUnitOfWork _unitOfWork, IMapper _mapper, UserManager<AppUser> _userManager) : IStudentService
{
    public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
    {
        var repo = _unitOfWork.GetRepository<Student, int>();
        var students = await repo.GetAllAsync();
        var studentDtos = _mapper.Map<IEnumerable<StudentDto>>(students);

        return studentDtos;
    }

    public async Task<StudentDto> GetStudentByIdAsync(int id)
    {
        var repo = _unitOfWork.GetRepository<Student, int>();
        var student = await repo.GetByIdAsync(id);
        if(student == null)
        {
            throw new StudentNotFoundException(id);
        }
        var studentDto = _mapper.Map<StudentDto>(student);

        return studentDto;
    }
    public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var user = new AppUser
                {
                    UserName = createStudentDto.Email,
                    Email = createStudentDto.Email,
                    EmailConfirmed = true
                };
    
            var result = await _userManager.CreateAsync(user, createStudentDto.Password);
            if (!result.Succeeded)
            {
                throw new BadRequestException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
            
            var roleResult = await _userManager.AddToRoleAsync(user, Roles.Student);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to add user to student role.");
            }

            var student = _mapper.Map<Student>(createStudentDto);
            student.UserId = user.Id;
    
            var repo = _unitOfWork.GetRepository<Student, int>();
            repo.Add(student);

            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitTransactionAsync();
            return _mapper.Map<StudentDto>(student);
        }
        catch (System.Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
    {
        var repo = _unitOfWork.GetRepository<Student, int>();
        var student = await repo.GetByIdAsync(id);
        if(student == null)
        {
            throw new StudentNotFoundException(id);
        }
        _mapper.Map(updateStudentDto, student);
        repo.Update(student);
        await _unitOfWork.SaveChangesAsync();

    }
    public async Task DeleteStudentAsync(int id)
    {
        var repo = _unitOfWork.GetRepository<Student, int>();
        var student = await repo.GetByIdAsync(id);
        if(student == null)
        {
            throw new StudentNotFoundException(id);
        }

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            student.IsDeleted = true;
            repo.Update(student);
            await _unitOfWork.SaveChangesAsync();

            var user = await _userManager.FindByIdAsync(student.UserId);
            if (user == null)
            {
                throw new InvalidOperationException("Student user not found.");
            }

            var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Failed to lock student user.");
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