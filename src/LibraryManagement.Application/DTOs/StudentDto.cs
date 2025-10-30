namespace LibraryManagement.Application.DTOs;

public class StudentDto
{
    public int Id { get; set; }
    public string RegistrationCode { get; set; } = string.Empty; // Matrícula
    public string Name { get; set; } = string.Empty; // Nome do aluno
    public string? Email { get; set; }
}


