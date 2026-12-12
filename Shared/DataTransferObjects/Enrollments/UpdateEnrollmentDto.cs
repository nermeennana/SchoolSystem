using System;
using Shared.Enums;

namespace Shared.DataTransferObjects.Enrollments;

public class UpdateEnrollmentDto
{
    public EnrollmentStatus Status { get; set; }
    public int? Grade { get; set; }
}
