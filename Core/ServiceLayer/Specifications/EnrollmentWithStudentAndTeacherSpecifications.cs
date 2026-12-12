using System;
using DomainLayer.Models;

namespace ServiceLayer.Specifications;

public class EnrollmentWithStudentAndTeacherSpecifications : BaseSpecifications<Enrollment, int>
{
    public EnrollmentWithStudentAndTeacherSpecifications() : base(null)
    {
        AddInclude(e => e.Student);
        AddInclude(e => e.Teacher);
    }
    public EnrollmentWithStudentAndTeacherSpecifications(int enrollmentId) : base(e => e.Id == enrollmentId)
    {
        AddInclude(e => e.Student);
        AddInclude(e => e.Teacher);
    }
}
