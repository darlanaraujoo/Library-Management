namespace LibraryManagement.Domain.Entities;

public class Class : Entity
{
    public string Code { get; set; } = string.Empty; // Código da turma
    public string Title { get; set; } = string.Empty; // Título da turma
    public string? Description { get; set; } // Descrição (opcional)

    public ICollection<Student> Students { get; set; } = new List<Student>();
}


