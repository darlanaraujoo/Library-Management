namespace LibraryManagement.Domain.Entities;

// Usuário da aplicação (preparado para JWT futuramente)
public class AppUser : Entity
{
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    // Hash de senha e salt poderiam ser adicionados quando implementar autenticação
}


