using System;
using Shared.Enums;

namespace Shared.DataTransferObjects.Enrollments;

public class EnrollmentDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName {get; set; } = null!;
    public int TeacherId { get; set; }
    public string TeacherName {get; set; } = null!;
    public EnrollmentStatus Status { get; set; }
    public int Year { get; set; }
    public int? Grade { get; set; }
}
