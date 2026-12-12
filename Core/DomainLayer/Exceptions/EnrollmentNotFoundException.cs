using System;

namespace DomainLayer.Exceptions;

public sealed class EnrollmentNotFoundException(int id): NotFoundException($"Enrollment with ID {id} was not found.")
{

}
