using System;

namespace Shared.DataTransferObjects.Teachers;

public class TeacherDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public string PhoneNumber {get; set; } = null!;
    public int SubjectId {get; set; }
    public string SubjectName {get; set; } = null!;

}
