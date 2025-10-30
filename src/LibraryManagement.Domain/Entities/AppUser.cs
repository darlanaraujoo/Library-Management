namespace LibraryManagement.Domain.Entities;

// Usuário da aplicação (preparado para JWT futuramente)
public class AppUser : Entity
{
    public string UserName { get; set; } = string.Empty; // Nome de usuário
    public string FullName { get; set; } = string.Empty; // Nome completo
    public string Email { get; set; } = string.Empty; // E-mail
    public string? PhoneNumber { get; set; } // Telefone (opcional)

    // Hash de senha e salt poderiam ser adicionados quando implementar autenticação
}


