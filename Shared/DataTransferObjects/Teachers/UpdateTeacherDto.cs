using System;

namespace Shared.DataTransferObjects.Teachers;

public class UpdateTeacherDto
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string PhoneNumber {get; set; } = null!;
    public int SubjectId {get; set; }
}
