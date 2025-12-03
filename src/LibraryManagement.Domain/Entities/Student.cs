namespace LibraryManagement.Domain.Entities;

public class Student : Entity
{
    public string RegistrationCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }

    public ICollection<Class> Classes { get; set; } = new List<Class>();
}


