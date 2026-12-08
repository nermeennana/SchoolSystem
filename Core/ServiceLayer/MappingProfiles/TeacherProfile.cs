using System;
using AutoMapper;
using DomainLayer.Models;
using Shared.DataTransferObjects.Teachers;

namespace ServiceLayer.MappingProfiles;

public class TeacherProfile : Profile
{
    public TeacherProfile()
    {
        CreateMap<Teacher, TeacherDto>();
        CreateMap<UpdateTeacherDto, Teacher>();
        CreateMap<CreateTeacherDto, Teacher>();
    }
}

