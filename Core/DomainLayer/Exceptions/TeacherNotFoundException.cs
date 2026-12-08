using System;

namespace DomainLayer.Exceptions;

public sealed class TeacherNotFoundException(int id) : NotFoundException($"Teacher with ID {id} was not found.")
{
    
}
