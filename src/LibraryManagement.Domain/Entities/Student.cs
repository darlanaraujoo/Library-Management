namespace LibraryManagement.Domain.Entities;

public class Student : Entity
{
    public string RegistrationCode { get; set; } = string.Empty; // Matrícula
    public string Name { get; set; } = string.Empty; // Nome do aluno
    public string? Email { get; set; } // E-mail

    public ICollection<Class> Classes { get; set; } = new List<Class>();
}


