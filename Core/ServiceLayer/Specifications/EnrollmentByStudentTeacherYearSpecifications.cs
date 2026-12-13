using System;
using DomainLayer.Models;

namespace ServiceLayer.Specifications;

public class EnrollmentByStudentTeacherYearSpecifications : BaseSpecifications<Enrollment, int>
{
    public EnrollmentByStudentTeacherYearSpecifications(int studentId, int teacherId, int year) : base(e => e.StudentId == studentId && e.TeacherId == teacherId && e.Year == year)
    {
    }

}
