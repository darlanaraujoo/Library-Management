namespace LibraryManagement.Domain.Entities;

public class Author : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}


