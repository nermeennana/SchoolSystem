using System;
using DomainLayer.Models;

namespace ServiceLayer.Specifications;

public class AttendanceByEnrollmentDateSpecifications: BaseSpecifications<Attendance, int>
{
    public AttendanceByEnrollmentDateSpecifications(int enrollmentId, DateOnly date): base(a => a.EnrollmentId == enrollmentId && a.Date == date)
    {
        
    }
}
