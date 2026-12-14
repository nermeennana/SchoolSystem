using System;
using Shared.Enums;

namespace Shared.DataTransferObjects.Attendances;

public class UpdateAttendanceDto
{
    public AttendanceStatus Status { get; set; }
}
