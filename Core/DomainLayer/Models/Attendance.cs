using System;
using Shared.Enums;

namespace DomainLayer.Models;

public class Attendance : BaseEntity<int>
{
    public int EnrollmentId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
}
