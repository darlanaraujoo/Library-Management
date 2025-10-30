namespace LibraryManagement.Application.Services.Interfaces;

public interface IBaseService<TDto>
{
    Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<int> CreateAsync(TDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, TDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}


