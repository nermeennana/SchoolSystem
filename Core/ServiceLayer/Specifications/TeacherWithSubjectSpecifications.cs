using System;
using DomainLayer.Models;

namespace ServiceLayer.Specifications;

public class TeacherWithSubjectSpecifications : BaseSpecifications<Teacher, int>
{
    public TeacherWithSubjectSpecifications() : base(null)
    {
        AddInclude(t => t.Subject);
    }
    public TeacherWithSubjectSpecifications(int teacherId) : base(t => t.Id == teacherId)
    {
        AddInclude(t => t.Subject);
    }
}
