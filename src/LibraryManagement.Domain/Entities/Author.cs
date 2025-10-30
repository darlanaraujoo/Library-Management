namespace LibraryManagement.Domain.Entities;

public class Author : Entity
{
    public string Name { get; set; } = string.Empty; // Nome do autor
    public string? Bio { get; set; } // Biografia (opcional)

    public ICollection<Book> Books { get; set; } = new List<Book>();
}


