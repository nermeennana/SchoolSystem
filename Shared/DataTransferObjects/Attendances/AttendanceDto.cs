using System;
using Shared.Enums;

namespace Shared.DataTransferObjects.Attendances;

public class AttendanceDto
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
}
