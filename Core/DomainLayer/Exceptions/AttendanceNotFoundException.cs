using System;

namespace DomainLayer.Exceptions;

public sealed class AttendanceNotFoundException(int id) : NotFoundException($"Attendance with ID {id} not found.")
{

}
