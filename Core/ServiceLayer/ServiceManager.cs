using System;
using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.AspNetCore.Identity;
using ServiceAbstractionLayer;

namespace ServiceLayer;

public class ServiceManager(IMapper _mapper, IUnitOfWork _unitOfWork, UserManager<AppUser> _userManager) : IServiceManager
{
    private readonly Lazy<ISubjectService> _lazySubjectService = new(() => new SubjectService(_unitOfWork, _mapper));
    public ISubjectService SubjectService => _lazySubjectService.Value;

    private readonly Lazy<IStudentService> _lazyStudentService = new(() => new StudentService(_unitOfWork, _mapper, _userManager));
    public IStudentService StudentService => _lazyStudentService.Value;

    private readonly Lazy<ITeacherService> _lazyTeacherService = new(() => new TeacherService(_unitOfWork, _mapper, _userManager));
    public ITeacherService TeacherService => _lazyTeacherService.Value;

    private readonly Lazy<IEnrollmentService> _lazyEnrollmentService = new(() => new EnrollmentService(_unitOfWork, _mapper));
    public IEnrollmentService EnrollmentService => _lazyEnrollmentService.Value;

    private readonly Lazy<IAttendanceService> _lazyAttendanceService = new(() => new AttendanceService(_unitOfWork, _mapper));
    public IAttendanceService AttendanceService => _lazyAttendanceService.Value;
}
