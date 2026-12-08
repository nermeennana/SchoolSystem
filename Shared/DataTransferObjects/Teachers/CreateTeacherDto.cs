using System;

namespace Shared.DataTransferObjects.Teachers;

public class CreateTeacherDto
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string PhoneNumber {get; set; } = null!;
    public int SubjectId {get; set; }
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
