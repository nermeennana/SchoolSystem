using System;
using Shared.Enums;

namespace Shared.DataTransferObjects.Attendances;

public class CreateAttendanceDto
{
    public int EnrollmentId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
}
