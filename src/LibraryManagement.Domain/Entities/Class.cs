namespace LibraryManagement.Domain.Entities;

public class Class : Entity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();
}


