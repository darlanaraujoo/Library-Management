namespace LibraryManagement.Domain.Entities;

public class Book : Entity
{
    public string Name { get; set; } = string.Empty; // Nome do livro
    public string? Description { get; set; } // Descrição do livro
    public int Year { get; set; } // Ano de publicação

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}


