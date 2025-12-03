using System.Linq.Expressions;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Domain.Interfaces;

public interface IRepository<TEntity> where TEntity : Entity
{
    Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}


