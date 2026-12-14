using System;
using AutoMapper;
using DomainLayer.Models;
using Shared.DataTransferObjects.Attendances;

namespace ServiceLayer.MappingProfiles;

public class AttendanceProfile : Profile
{
    public AttendanceProfile()
    {
        CreateMap<Attendance, AttendanceDto>();
        CreateMap<CreateAttendanceDto, Attendance>();
        CreateMap<UpdateAttendanceDto, Attendance>();
    }
}
