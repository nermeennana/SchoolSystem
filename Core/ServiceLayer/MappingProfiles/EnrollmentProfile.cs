using System;
using AutoMapper;
using DomainLayer.Models;
using Shared.DataTransferObjects.Enrollments;

namespace ServiceLayer.MappingProfiles;

public class EnrollmentProfile : Profile
{
    public EnrollmentProfile()
    {
        CreateMap<Enrollment, EnrollmentDto>();
        CreateMap<CreateEnrollmentDto, Enrollment>();
        CreateMap<UpdateEnrollmentDto, Enrollment>();
    }
}
