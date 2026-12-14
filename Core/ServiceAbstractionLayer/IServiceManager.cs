using System;

namespace ServiceAbstractionLayer;

public interface IServiceManager
{
    ISubjectService SubjectService { get; }
    IStudentService StudentService { get; }
    ITeacherService TeacherService { get; }
    IEnrollmentService EnrollmentService { get; }
    IAttendanceService AttendanceService { get; }
}
