using System;

namespace Shared.DataTransferObjects.Enrollments;

public class CreateEnrollmentDto
{
    public int StudentId { get; set; }
    public int TeacherId { get; set; }
    public int Year { get; set; }
}
