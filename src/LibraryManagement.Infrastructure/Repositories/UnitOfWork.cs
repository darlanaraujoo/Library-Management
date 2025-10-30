using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Infrastructure.Persistence;

namespace LibraryManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _dbContext;

    public IRepository<Book> Books { get; }
    public IRepository<Author> Authors { get; }
    public IRepository<Student> Students { get; }
    public IRepository<Class> Classes { get; }

    public UnitOfWork(LibraryDbContext dbContext)
    {
        _dbContext = dbContext;
        Books = new BaseRepository<Book>(_dbContext);
        Authors = new BaseRepository<Author>(_dbContext);
        Students = new BaseRepository<Student>(_dbContext);
        Classes = new BaseRepository<Class>(_dbContext);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _dbContext.SaveChangesAsync(cancellationToken);

    public ValueTask DisposeAsync() => _dbContext.DisposeAsync();
}


