namespace LibraryManagement.Application.DTOs;

public class ClassDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty; // Código da turma
    public string Title { get; set; } = string.Empty; // Título
    public string? Description { get; set; }
}


